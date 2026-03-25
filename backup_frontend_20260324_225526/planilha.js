(() => {
    function init() {
        const state = {
            cidades: [],
            planilha: null,
            linhas: [],
            filtros: {
                cliente: "",
                estacao: "",
                porta: "",
                ip: "",
                cir: "",
                designacao: ""
            },
            showPosZte: true
        };

        const cityList = document.getElementById("cityList");
        const citySearch = document.getElementById("citySearch");
        const sheetBody = document.getElementById("sheetBody");
        const planilhaHeader = document.getElementById("planilhaHeader");
        const planilhaStatus = document.getElementById("planilhaStatus");
        const addRowBtn = document.getElementById("addRowBtn");

        const filterInputs = {
            cliente: document.getElementById("filterCliente"),
            estacao: document.getElementById("filterEstacao"),
            porta: document.getElementById("filterPorta"),
            ip: document.getElementById("filterIp"),
            cir: document.getElementById("filterCir"),
            designacao: document.getElementById("filterDesignacao")
        };

        function setStatus(message, tone = "") {
            planilhaStatus.textContent = message;
            planilhaStatus.className = tone ? `text-${tone} small` : "text-muted small";
        }

        function clearTable(message) {
            sheetBody.innerHTML = `
                <tr class="empty-row">
                    <td colspan="12" class="text-center text-muted">${message}</td>
                </tr>
            `;
        }

        function fetchJson(url, options) {
            return fetch(url, options).then(async (response) => {
                if (!response.ok) {
                    const text = await response.text();
                    throw new Error(text || "Erro ao carregar dados.");
                }
                if (response.status === 204) {
                    return null;
                }
                const text = await response.text();
                return text ? JSON.parse(text) : null;
            });
        }

        function formatNumber(value) {
            if (value === null || value === undefined) return "0";
            return Number(value).toLocaleString("pt-BR", { minimumFractionDigits: 0, maximumFractionDigits: 2 });
        }

        function renderCities(list) {
            cityList.innerHTML = "";

            if (!list.length) {
                cityList.innerHTML = "<p class=\"text-muted small\">Nenhuma cidade encontrada.</p>";
                return;
            }

            list.forEach((cidade) => {
                const details = document.createElement("details");
                details.className = "tree-group";

                const summary = document.createElement("summary");
                summary.textContent = `${cidade.nome} (${cidade.codigo})`;
                details.appendChild(summary);

                const stationsWrap = document.createElement("div");
                stationsWrap.className = "tree-children";

                if (cidade.estacoesEntrega && cidade.estacoesEntrega.length) {
                    cidade.estacoesEntrega.forEach((estacao) => {
                        const btn = document.createElement("button");
                        btn.type = "button";
                        btn.className = "tree-item";
                        btn.innerHTML = `
                            <div class="tree-title">${estacao.nome}</div>
                            <div class="tree-metrics">
                                <span>Total: ${formatNumber(estacao.bandaTotal)}</span>
                                <span>Em uso: ${formatNumber(estacao.totalEmUso)}</span>
                            </div>
                        `;
                        btn.addEventListener("click", () => {
                            document.querySelectorAll(".tree-item.active").forEach((el) => el.classList.remove("active"));
                            btn.classList.add("active");
                            loadPlanilha(estacao.id);
                        });
                        stationsWrap.appendChild(btn);
                    });
                } else {
                    const empty = document.createElement("p");
                    empty.className = "text-muted small";
                    empty.textContent = "Sem estacoes cadastradas.";
                    stationsWrap.appendChild(empty);
                }

                details.appendChild(stationsWrap);
                cityList.appendChild(details);
            });
        }

        function applyCityFilter() {
            const term = (citySearch.value || "").trim().toLowerCase();
            if (!term) {
                renderCities(state.cidades);
                return;
            }

            const filtered = state.cidades
                .map((cidade) => {
                    const cityMatch = cidade.nome.toLowerCase().includes(term)
                        || cidade.codigo.toLowerCase().includes(term);
                    const stations = (cidade.estacoesEntrega || []).filter((estacao) =>
                        estacao.nome.toLowerCase().includes(term)
                    );

                    if (cityMatch || stations.length) {
                        return {
                            ...cidade,
                            estacoesEntrega: cityMatch ? cidade.estacoesEntrega : stations
                        };
                    }
                    return null;
                })
                .filter(Boolean);

            renderCities(filtered);
        }

        function renderHeader() {
            if (!state.planilha) return;
            const bandaValue = Number(state.planilha.bandaInstancia1 ?? state.planilha.bandaTotal ?? 0);
            planilhaHeader.innerHTML = `
                <div class="breadcrumb-title">${state.planilha.cidadeNome} > ${state.planilha.estacaoEntregaNome} > Planilha Operacional</div>
                <div class="context-main d-flex flex-column flex-md-row align-items-md-center justify-content-between gap-2">
                    <div>
                        <h5 class="mb-1">${state.planilha.estacaoEntregaNome}</h5>
                        <small class="text-muted">Cidade: ${state.planilha.cidadeNome}</small>
                    </div>
                    <div class="d-flex flex-wrap align-items-center gap-2">
                        <button id="bandaTotalAdd" class="btn btn-outline-secondary btn-sm">Adicionar banda total do site</button>
                        <input id="bandaTotalInput" class="form-control form-control-sm" type="number" step="0.01" value="${bandaValue}" style="max-width:140px;" />
                        <button id="bandaTotalSave" class="btn btn-outline-primary btn-sm">Gravar</button>
                    </div>
                </div>
            `;
            attachBandaHandlers();
        }

        function attachBandaHandlers() {
            const input = document.getElementById("bandaTotalInput");
            const saveBtn = document.getElementById("bandaTotalSave");
            const addBtn = document.getElementById("bandaTotalAdd");
            if (!input || !saveBtn || !addBtn) return;

            addBtn.addEventListener("click", () => {
                input.focus();
                input.select();
            });

            input.addEventListener("keydown", (event) => {
                if (event.key === "Enter") {
                    event.preventDefault();
                    saveBtn.click();
                }
            });

            saveBtn.addEventListener("click", async () => {
                if (!state.planilha) return;
                const raw = (input.value || "").trim();
                const banda = Number(raw.replace(",", "."));

                if (Number.isNaN(banda) || banda < 0) {
                    setStatus("Informe uma banda valida.", "danger");
                    return;
                }

                try {
                    saveBtn.disabled = true;
                    setStatus("Salvando banda total...", "primary");

                    const result = await fetchJson(`/api/planilha/estacao-entrega/${state.planilha.estacaoEntregaId}/banda`, {
                        method: "PUT",
                        headers: { "Content-Type": "application/json" },
                        body: JSON.stringify({ banda })
                    });

                    if (result && state.planilha) {
                        state.planilha.bandaTotal = result.bandaTotal ?? state.planilha.bandaTotal;
                        state.planilha.bandaInstancia1 = result.bandaInstancia1 ?? state.planilha.bandaInstancia1;
                        input.value = Number(state.planilha.bandaInstancia1 ?? state.planilha.bandaTotal ?? 0);
                    }

                    await loadCidades();
                    setStatus("Banda total atualizada.", "success");
                } catch (err) {
                    setStatus(err.message || "Erro ao salvar banda.", "danger");
                } finally {
                    saveBtn.disabled = false;
                }
            });
        }

        function renderRows(rows) {
            if (!rows.length) {
                clearTable("Nenhum registro encontrado.");
                return;
            }

            sheetBody.innerHTML = "";

            rows.forEach((row) => {
                const tr = document.createElement("tr");
                tr.dataset.id = row.designacaoId || "";
                tr.innerHTML = `
                    <td>${row.posicao || ""}</td>
                    <td>${row.porta || ""}</td>
                    <td data-col="poszte" class="${state.showPosZte ? "" : "col-hidden"}">${row.posZte || ""}</td>
                    <td>${row.ip || ""}</td>
                    <td>${row.clienteNome || ""}</td>
                    <td>${row.estacaoClienteCodigo || ""}</td>
                    <td>${formatDate(row.data)}</td>
                    <td>${row.vel ?? ""}</td>
                    <td>${row.oswf || ""}</td>
                    <td>${row.cir || ""}</td>
                    <td>${row.designacaoTexto || ""}</td>
                    <td>
                        <div class="d-flex gap-1">
                            <button class="btn btn-primary btn-sm" data-action="edit">Editar</button>
                            <button class="btn btn-danger btn-sm" data-action="remove">Remover</button>
                        </div>
                    </td>
                `;
                sheetBody.appendChild(tr);
            });
        }

        function formatDate(value) {
            if (!value) return "";
            return value;
        }

        function applyFilters() {
            if (!state.linhas.length) {
                renderRows([]);
                return;
            }

            const filtered = state.linhas.filter((row) => {
                const matchCliente = (row.clienteNome || "").toLowerCase().includes(state.filtros.cliente);
                const matchEstacao = (row.estacaoClienteCodigo || "").toLowerCase().includes(state.filtros.estacao);
                const matchPorta = (row.porta || "").toLowerCase().includes(state.filtros.porta);
                const matchIp = (row.ip || "").toLowerCase().includes(state.filtros.ip);
                const matchCir = (row.cir || "").toLowerCase().includes(state.filtros.cir);
                const matchDesignacao = (row.designacaoTexto || "").toLowerCase().includes(state.filtros.designacao);

                return matchCliente && matchEstacao && matchPorta && matchIp && matchCir && matchDesignacao;
            });

            renderRows(filtered);
        }

        function attachFilterHandlers() {
            Object.entries(filterInputs).forEach(([key, input]) => {
                input.addEventListener("input", () => {
                    state.filtros[key] = input.value.trim().toLowerCase();
                    applyFilters();
                });
            });
        }

        function createSelect(options, placeholder, size = "form-select form-select-sm") {
            const select = document.createElement("select");
            select.className = size;

            const placeholderOption = document.createElement("option");
            placeholderOption.value = "";
            placeholderOption.textContent = placeholder;
            select.appendChild(placeholderOption);

            options.forEach((opt) => {
                const option = document.createElement("option");
                option.value = opt.value;
                option.textContent = opt.label;
                select.appendChild(option);
            });

            return select;
        }

        function createEditableRow(atTop = true) {
            if (!state.planilha) return;

            const row = document.createElement("tr");
            row.className = "edit-row";

            const interfaceOptions = state.planilha.lookups.interfacesPorta.map((i) => ({
                value: String(i.id),
                label: `${i.porta} - ${i.ip}`
            }));
            interfaceOptions.push({ value: "__new__", label: "Nova interface..." });

            const interfaceSelect = createSelect(interfaceOptions, "Interface");

            const portaInput = document.createElement("input");
            portaInput.className = "form-control form-control-sm";
            const posicaoInput = document.createElement("input");
            posicaoInput.className = "form-control form-control-sm";
            posicaoInput.readOnly = true;
            posicaoInput.placeholder = "Auto";
            const posZteInput = document.createElement("input");
            posZteInput.className = "form-control form-control-sm";
            const ipInput = document.createElement("input");
            ipInput.className = "form-control form-control-sm";

            const clienteOptions = state.planilha.lookups.clientes.map((c) => ({
                value: String(c.id),
                label: c.nome
            }));
            clienteOptions.push({ value: "__new__", label: "Novo cliente..." });
            const clienteSelect = createSelect(clienteOptions, "Cliente");
            const clienteNovoInput = document.createElement("input");
            clienteNovoInput.className = "form-control form-control-sm";
            clienteNovoInput.placeholder = "Nome do cliente";
            clienteNovoInput.style.display = "none";

            const estacaoSelect = document.createElement("select");
            estacaoSelect.className = "form-select form-select-sm";
            const estacaoNovoInput = document.createElement("input");
            estacaoNovoInput.className = "form-control form-control-sm";
            estacaoNovoInput.placeholder = "Codigo da estacao";
            estacaoNovoInput.style.display = "none";
            const allEstacoes = state.planilha.lookups.estacoesCliente;

            const dataInput = document.createElement("input");
            dataInput.className = "form-control form-control-sm";
            dataInput.type = "date";

            const velInput = document.createElement("input");
            velInput.className = "form-control form-control-sm";
            velInput.type = "number";
            velInput.step = "0.01";

            const oswfInput = document.createElement("input");
            oswfInput.className = "form-control form-control-sm";

            const cirInput = document.createElement("input");
            cirInput.className = "form-control form-control-sm";

            const designacaoInput = document.createElement("input");
            designacaoInput.className = "form-control form-control-sm";

            const saveBtn = document.createElement("button");
            saveBtn.type = "button";
            saveBtn.className = "btn btn-success btn-sm";
            saveBtn.textContent = "Gravar";

            const cancelBtn = document.createElement("button");
            cancelBtn.type = "button";
            cancelBtn.className = "btn btn-outline-secondary btn-sm";
            cancelBtn.textContent = "Cancelar";

            function rebuildEstacaoOptions(clienteId) {
                estacaoSelect.innerHTML = "";
                const placeholderOption = document.createElement("option");
                placeholderOption.value = "";
                placeholderOption.textContent = "Estacao";
                estacaoSelect.appendChild(placeholderOption);

                const filtered = clienteId
                    ? allEstacoes.filter((e) => e.clienteId === clienteId)
                    : [];

                filtered.forEach((e) => {
                    const option = document.createElement("option");
                    option.value = String(e.id);
                    option.textContent = e.codigo;
                    estacaoSelect.appendChild(option);
                });

                const newOption = document.createElement("option");
                newOption.value = "__new__";
                newOption.textContent = "Nova estacao...";
                estacaoSelect.appendChild(newOption);
            }



                    estacaoSelect.value = "__new__";
                    estacaoNovoInput.style.display = "block";
                } else {
                    clienteNovoInput.style.display = "none";
                    const id = Number(clienteSelect.value || 0);
                    rebuildEstacaoOptionsEdit(id || null);
                    estacaoSelect.value = "";
                    estacaoNovoInput.style.display = "none";
                }
            });

            estacaoSelect.addEventListener("change", () => {
                estacaoNovoInput.style.display = estacaoSelect.value === "__new__" ? "block" : "none";
            });

            if (clienteSelect.value) {
                rebuildEstacaoOptionsEdit(Number(clienteSelect.value));
            } else {
                rebuildEstacaoOptionsEdit(null);
            }


            clienteSelect.addEventListener("change", () => {
                if (clienteSelect.value === "__new__") {
                    clienteNovoInput.style.display = "block";
                    rebuildEstacaoOptions(null);
                    estacaoSelect.value = "__new__";
                    estacaoNovoInput.style.display = "block";
                } else {
                    clienteNovoInput.style.display = "none";
                    rebuildEstacaoOptions(Number(clienteSelect.value || 0));
                    estacaoSelect.value = "";
                    estacaoNovoInput.style.display = "none";
                }
            });

            estacaoSelect.addEventListener("change", () => {
                estacaoNovoInput.style.display = estacaoSelect.value === "__new__" ? "block" : "none";
            });

            saveBtn.addEventListener("click", async () => {
                try {
                    saveBtn.disabled = true;
                    setStatus("Salvando linha...", "primary");

                    const payload = {
                        estacaoEntregaId: state.planilha.estacaoEntregaId
                    };

                    if (dataInput.value) {
                        payload.data = dataInput.value;
                    }
                    if (velInput.value) {
                        payload.vel = Number(velInput.value);
                    }
                    const oswf = oswfInput.value.trim();
                    if (oswf) {
                        payload.oswf = oswf;
                    }
                    const cir = cirInput.value.trim();
                    if (cir) {
                        payload.cir = cir;
                    }
                    const designacao = designacaoInput.value.trim();
                    if (designacao) {
                        payload.designacaoTexto = designacao;
                    }

                    if (clienteSelect.value === "__new__") {
                        const nome = clienteNovoInput.value.trim();
                        if (nome) {
                            payload.clienteNome = nome;
                        }
                    } else if (clienteSelect.value) {
                        payload.clienteId = Number(clienteSelect.value);
                    }

                    if (estacaoSelect.value === "__new__") {
                        const codigo = estacaoNovoInput.value.trim();
                        if (codigo) {
                            payload.estacaoClienteCodigo = codigo;
                        }
                    } else if (estacaoSelect.value) {
                        payload.estacaoClienteId = Number(estacaoSelect.value);
                    }

                    if (interfaceSelect.value === "__new__") {
                        const porta = portaInput.value.trim();
                        const ip = ipInput.value.trim();
                        if (!porta || !ip) {
                            setStatus("Porta e IP sao obrigatorios.", "danger");
                            saveBtn.disabled = false;
                            return;
                        }
                        payload.porta = porta;
                        payload.posZte = posZteInput.value.trim() || null;
                        payload.ip = ip;
                    } else if (interfaceSelect.value) {
                        payload.interfacePortaId = Number(interfaceSelect.value);
                    }

                    await fetchJson("/api/planilha/linha", {
                        method: "POST",
                        headers: { "Content-Type": "application/json" },
                        body: JSON.stringify(payload)
                    });

                    await loadPlanilha(state.planilha.estacaoEntregaId);
                    await loadCidades();
                    setStatus("Linha adicionada com sucesso.", "success");
                } catch (err) {
                    setStatus(err.message || "Erro ao salvar linha.", "danger");
                    saveBtn.disabled = false;
                }
            });

            cancelBtn.addEventListener("click", () => {
                row.remove();
            });

            row.appendChild(createCell(posicaoInput));
            row.appendChild(createCell(interfaceSelect, portaInput));
            if (state.showPosZte) {
                row.appendChild(createCell(posZteInput, "poszte"));
            }
            row.appendChild(createCell(ipInput));
            row.appendChild(createCell(clienteInput));
            row.appendChild(createCell(estacaoInput));
            row.appendChild(createCell(dataInput));
            row.appendChild(createCell(velInput));
            row.appendChild(createCell(oswfInput));
            row.appendChild(createCell(cirInput));
            row.appendChild(createCell(designacaoInput));
            row.appendChild(createCell(saveBtn, cancelBtn));

            if (atTop) {
                sheetBody.prepend(row);
            } else {
                sheetBody.appendChild(row);
            }

            interfaceSelect.value = "__new__";
            interfaceSelect.dispatchEvent(new Event("change"));
            clienteSelect.value = "__new__";
            clienteNovoInput.style.display = "block";
            rebuildEstacaoOptions(null);
            estacaoSelect.value = "__new__";
            estacaoNovoInput.style.display = "block";
        }

        function createBaseRow(atTop = true) {
            if (!state.planilha) return;

            const row = document.createElement("tr");
            row.className = "edit-row";

            const posicaoInput = document.createElement("input");
            posicaoInput.className = "form-control form-control-sm";
            posicaoInput.readOnly = true;
            posicaoInput.placeholder = "Auto";

            const portaInput = document.createElement("input");
            portaInput.className = "form-control form-control-sm";

            const posZteInput = document.createElement("input");
            posZteInput.className = "form-control form-control-sm";

            const ipInput = document.createElement("input");
            ipInput.className = "form-control form-control-sm";

            const saveBtn = document.createElement("button");
            saveBtn.type = "button";
            saveBtn.className = "btn btn-success btn-sm";
            saveBtn.textContent = "Gravar";

            const cancelBtn = document.createElement("button");
            cancelBtn.type = "button";
            cancelBtn.className = "btn btn-outline-secondary btn-sm";
            cancelBtn.textContent = "Cancelar";

            saveBtn.addEventListener("click", async () => {
                try {
                    saveBtn.disabled = true;
                    setStatus("Salvando base...", "primary");

                    const porta = portaInput.value.trim();
                    const ip = ipInput.value.trim();
                    if (!porta || !ip) {
                        setStatus("Porta e IP sao obrigatorios.", "danger");
                        saveBtn.disabled = false;
                        return;
                    }

                    const payload = {
                        estacaoEntregaId: state.planilha.estacaoEntregaId,
                        porta,
                        posZte: posZteInput.value.trim() || null,
                        ip
                    };

                    await fetchJson("/api/planilha/base", {
                        method: "POST",
                        headers: { "Content-Type": "application/json" },
                        body: JSON.stringify(payload)
                    });

                    await loadPlanilha(state.planilha.estacaoEntregaId);
                    setStatus("Base cadastrada.", "success");
                } catch (err) {
                    setStatus(err.message || "Erro ao salvar base.", "danger");
                    saveBtn.disabled = false;
                }
            });

            cancelBtn.addEventListener("click", () => {
                row.remove();
            });

            row.appendChild(createCell(posicaoInput));
            row.appendChild(createCell(portaInput));
            if (state.showPosZte) {
                row.appendChild(createCell(posZteInput, "poszte"));
            }
            row.appendChild(createCell(ipInput));
            row.appendChild(createCell(document.createElement("span")));
            row.appendChild(createCell(document.createElement("span")));
            row.appendChild(createCell(document.createElement("span")));
            row.appendChild(createCell(document.createElement("span")));
            row.appendChild(createCell(document.createElement("span")));
            row.appendChild(createCell(document.createElement("span")));
            row.appendChild(createCell(document.createElement("span")));
            row.appendChild(createCell(saveBtn, cancelBtn));

            if (atTop) {
                sheetBody.prepend(row);
            } else {
                sheetBody.appendChild(row);
            }
        }

        function createCell(...elements) {
            const td = document.createElement("td");
            const wrap = document.createElement("div");
            wrap.className = "d-grid gap-1";
            elements.forEach((el) => {
                if (typeof el === "string") {
                    td.dataset.col = el;
                    if (!state.showPosZte && el === "poszte") {
                        td.classList.add("col-hidden");
                    }
                    return;
                }
                wrap.appendChild(el);
            });
            if (wrap.childNodes.length > 0) {
                td.appendChild(wrap);
            }
            return td;
        }

        async function loadPlanilha(estacaoId) {
            try {
                addRowBtn.disabled = true;
                setStatus("Carregando planilha...", "primary");
                clearTable("Carregando...");

                const data = await fetchJson(`/api/planilha/estacao-entrega/${estacaoId}`);
                state.planilha = data;
                state.linhas = data.linhas || [];
                updatePosZteVisibility();

                renderHeader();
                applyFilters();
                addRowBtn.disabled = false;
                setStatus("Planilha carregada.", "success");
            } catch (err) {
                setStatus(err.message || "Erro ao carregar planilha.", "danger");
                clearTable("Nao foi possivel carregar os dados.");
            }
        }

        async function loadCidades() {
            try {
                cityList.innerHTML = "<p class=\"text-muted small\">Carregando cidades...</p>";
                const data = await fetchJson("/api/planilha/resumo");
                if (!Array.isArray(data)) {
                    throw new Error("Resposta invalida do servidor.");
                }
                state.cidades = data || [];
                renderCities(state.cidades);
                if (window) {
                    window.__planilhaState = state;
                }
            } catch (err) {
                const message = err && err.message ? err.message : "Erro ao carregar cidades.";
                cityList.innerHTML = `<p class="text-muted small">${message}</p>`;
                console.error("Erro loadCidades:", err);
            }
        }

        function updatePosZteVisibility() {
            state.showPosZte = state.linhas.some((row) => (row.posZte || "").trim() !== "");
            const header = document.querySelector('th[data-col="poszte"]');
            if (header) {
                header.classList.toggle("col-hidden", !state.showPosZte);
            }
        }

        sheetBody.addEventListener("click", async (event) => {
            const button = event.target.closest("button[data-action]");
            if (!button) return;

            const row = button.closest("tr");
            if (!row) return;

            const action = button.dataset.action;
            const id = row.dataset.id;

            if (action === "remove") {
                if (!id) return;
                if (!confirm("Remover esta linha?")) return;
                try {
                    await fetchJson(`/api/designacoes/${id}`, { method: "DELETE" });
                    await loadPlanilha(state.planilha.estacaoEntregaId);
                    await loadCidades();
                    setStatus("Linha removida.", "success");
                } catch (err) {
                    setStatus(err.message || "Erro ao remover linha.", "danger");
                }
            }

            if (action === "edit") {
                if (row.classList.contains("edit-row")) return;
                startEditRow(row);
            }
        });

        function startEditRow(row) {
            const id = row.dataset.id;
            const data = state.linhas.find((l) => String(l.designacaoId) === String(id));
            if (!data) return;

            row.classList.add("edit-row");
            row.innerHTML = "";

            const interfaceOptions = state.planilha.lookups.interfacesPorta.map((i) => ({
                value: String(i.id),
                label: `${i.porta} - ${i.ip}`
            }));

            const interfaceSelect = createSelect(interfaceOptions, "Interface");
            interfaceSelect.value = String(data.interfacePortaId || "");

            const portaInput = document.createElement("input");
            portaInput.className = "form-control form-control-sm";
            portaInput.value = data.porta;
            portaInput.readOnly = true;

            const posicaoInput = document.createElement("input");
            posicaoInput.className = "form-control form-control-sm";
            posicaoInput.readOnly = true;
            posicaoInput.placeholder = "Auto";
            posicaoInput.readOnly = true;
            posicaoInput.value = data.posicao;
            posicaoInput.readOnly = true;

            const posZteInput = document.createElement("input");
            posZteInput.className = "form-control form-control-sm";
            posZteInput.value = data.posZte;
            posZteInput.readOnly = true;

            const ipInput = document.createElement("input");
            ipInput.className = "form-control form-control-sm";
            ipInput.value = data.ip;
            ipInput.readOnly = true;

            const clienteInput = document.createElement("input");
            clienteInput.className = "form-control form-control-sm";
            clienteInput.placeholder = "Cliente";
            clienteInput.value = data.clienteNome || "";

            const estacaoInput = document.createElement("input");
            estacaoInput.className = "form-control form-control-sm";
            estacaoInput.placeholder = "Codigo da estacao";
            estacaoInput.value = data.estacaoClienteCodigo || "";


            const dataInput = document.createElement("input");
            dataInput.className = "form-control form-control-sm";
            dataInput.type = "date";
            dataInput.value = data.data || "";

            const velInput = document.createElement("input");
            velInput.className = "form-control form-control-sm";
            velInput.type = "number";
            velInput.step = "0.01";
            velInput.value = data.vel ?? "";

            const oswfInput = document.createElement("input");
            oswfInput.className = "form-control form-control-sm";
            oswfInput.value = data.oswf || "";

            const cirInput = document.createElement("input");
            cirInput.className = "form-control form-control-sm";
            cirInput.value = data.cir || "";

            const designacaoInput = document.createElement("input");
            designacaoInput.className = "form-control form-control-sm";
            designacaoInput.value = data.designacaoTexto || "";

            const saveBtn = document.createElement("button");
            saveBtn.type = "button";
            saveBtn.className = "btn btn-success btn-sm";
            saveBtn.textContent = "Gravar";

            const cancelBtn = document.createElement("button");
            cancelBtn.type = "button";
            cancelBtn.className = "btn btn-outline-secondary btn-sm";
            cancelBtn.textContent = "Cancelar";


            saveBtn.addEventListener("click", async () => {
                try {
                    saveBtn.disabled = true;
                    setStatus("Salvando alteracoes...", "primary");

                    const payload = {
                        interfacePortaId: Number(interfaceSelect.value || 0) || null
                    };

                    const clienteNome = clienteInput.value.trim();
                    if (clienteNome) {
                        payload.clienteNome = clienteNome;
                    }

                    const estacaoCodigo = estacaoInput.value.trim();
                    if (estacaoCodigo) {
                        if (!clienteNome) {
                            setStatus("Informe cliente para estacao.", "danger");
                            saveBtn.disabled = false;
                            return;
                        }
                        payload.estacaoClienteCodigo = estacaoCodigo;
                    }

                    if (dataInput.value) {
                        payload.data = dataInput.value;
                    }
                    if (velInput.value) {
                        payload.vel = Number(velInput.value);
                    }
                    const oswf = oswfInput.value.trim();
                    if (oswf) {
                        payload.oswf = oswf;
                    }
                    const cir = cirInput.value.trim();
                    if (cir) {
                        payload.cir = cir;
                    }
                    const designacao = designacaoInput.value.trim();
                    if (designacao) {
                        payload.designacaoTexto = designacao;
                    }

                    await fetchJson(`/api/designacoes/${id}`, {
                        method: "PUT",
                        headers: { "Content-Type": "application/json" },
                        body: JSON.stringify(payload)
                    });

                    await loadPlanilha(state.planilha.estacaoEntregaId);
                    await loadCidades();
                    setStatus("Linha atualizada.", "success");
                } catch (err) {
                    setStatus(err.message || "Erro ao salvar.", "danger");
                    saveBtn.disabled = false;
                }
            });

            cancelBtn.addEventListener("click", () => {
                applyFilters();
            });

            row.appendChild(createCell(posicaoInput));
            row.appendChild(createCell(interfaceSelect, portaInput));
            if (state.showPosZte) {
                row.appendChild(createCell(posZteInput));
            }
            row.appendChild(createCell(ipInput));
            row.appendChild(createCell(clienteInput));
            row.appendChild(createCell(estacaoInput));
            row.appendChild(createCell(dataInput));
            row.appendChild(createCell(velInput));
            row.appendChild(createCell(oswfInput));
            row.appendChild(createCell(cirInput));
            row.appendChild(createCell(designacaoInput));
            row.appendChild(createCell(saveBtn, cancelBtn));
        }

        addRowBtn.addEventListener("click", () => {
            if (!state.planilha) return;
            createEditableRow(true);
        });

        citySearch.addEventListener("input", applyCityFilter);

        attachFilterHandlers();
        loadCidades();
    }

    if (document.readyState === "loading") {
        document.addEventListener("DOMContentLoaded", init);
    } else {
        init();
    }
})();
