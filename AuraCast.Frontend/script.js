
let listaCidadesIBGE = [];

async function carregarCidadesIBGE() {
    try {
        const resposta = await fetch('https://servicodados.ibge.gov.br/api/v1/localidades/municipios');
        const dados = await resposta.json();

        listaCidadesIBGE = dados.map(c => {
            const uf = c.microrregiao?.mesorregiao?.UF?.sigla || "BR";
            return `${c.nome} - ${uf}`;
        });
    } catch (erro) {
    }
}

carregarCidadesIBGE();

function filtrarCidades() {
    const textoDigitado = document.getElementById('inputCidade').value.toLowerCase();
    const caixaSugestoes = document.getElementById('caixaSugestoes');
    caixaSugestoes.innerHTML = '';

    if (textoDigitado.length < 3) {
        caixaSugestoes.style.display = 'none';
        return;
    }

    const sugestoes = listaCidadesIBGE.filter(cidade => cidade.toLowerCase().includes(textoDigitado)).slice(0, 10);

    if (sugestoes.length > 0) {
        caixaSugestoes.style.display = 'block';
        sugestoes.forEach(cidade => {
            const div = document.createElement('div');
            div.className = 'sugestao-item';
            div.innerText = cidade;
            div.onclick = () => {
                document.getElementById('inputCidade').value = cidade;
                caixaSugestoes.style.display = 'none';
                console.log(`🖱️ 5. Você clicou em: ${cidade}`);
                buscarClima();
            };
            caixaSugestoes.appendChild(div);
        });
    } else {
        caixaSugestoes.style.display = 'none';
    }
}

function buscarPorLocalizacao() {
    const divResultado = document.getElementById('resultado');
    divResultado.innerHTML = "<p>Buscando sua localização...</p>";

    if (!navigator.geolocation) {
        divResultado.innerHTML = "<p class='erro'>Navegador não suporta GPS.</p>";
        return;
    }

    navigator.geolocation.getCurrentPosition(async (posicao) => {
        const lat = posicao.coords.latitude;
        const lon = posicao.coords.longitude;

        try {
            divResultado.innerHTML = "<p>Descobrindo o nome da sua cidade...</p>";
            const res = await fetch(`https://api.bigdatacloud.net/data/reverse-geocode-client?latitude=${lat}&longitude=${lon}&localityLanguage=pt`);
            const dadosLocal = await res.json();

            const cidadeLocalizada = `${dadosLocal.city} - ${dadosLocal.principalSubdivisionCode.split('-')[1]}`;
            document.getElementById('inputCidade').value = cidadeLocalizada;
            buscarClima();
        } catch (e) {
            divResultado.innerHTML = "<p class='erro'>Erro ao descobrir a cidade pelo GPS.</p>";
        }
    }, () => {
        divResultado.innerHTML = "<p class='erro'>Acesso à localização negado.</p>";
    });
}

function getDetalhesClima(condicao) {
    const texto = condicao.trim().toLowerCase();
    switch (true) {
        case texto.includes("chuva") || texto.includes("garoa"): return { icone: "🌧️", corFundo: "#A4B0BD" };
        case texto.includes("limpo") || texto.includes("sol"): return { icone: "☀️", corFundo: "#87CEEB" };
        case texto.includes("nuvem") || texto.includes("nublado"): return { icone: "☁️", corFundo: "#D3D3D3" };
        case texto.includes("tempestade") || texto.includes("raio"): return { icone: "⛈️", corFundo: "#708090" };
        case texto.includes("neve"): return { icone: "❄️", corFundo: "#FFFFFF" };
        default: return { icone: "🌤️", corFundo: "#f0f8ff" };
    }
}

async function buscarClima() {
    const inputCompleto = document.getElementById('inputCidade').value.trim();
    const divResultado = document.getElementById('resultado');
    document.getElementById('caixaSugestoes').style.display = 'none';

    if (!inputCompleto) {
        divResultado.innerHTML = "<p class='erro'>Por favor, digite uma cidade.</p>";
        return;
    }

    let termoDeBusca = inputCompleto;
    if (inputCompleto.includes(" - ")) {
        const partes = inputCompleto.split(" - ");
        termoDeBusca = `${partes[0]},${partes[1]},BR`;
    }

    divResultado.innerHTML = "<p>Consultando o clima no AuraCast...</p>";

    try {
        const resposta = await fetch(`http://localhost:5290/api/Previsao/${encodeURIComponent(termoDeBusca)}`);
        if (!resposta.ok) throw new Error("Não foi possível encontrar o clima dessa cidade.");

        const dadosDTO = await resposta.json();
        const detalhes = getDetalhesClima(dadosDTO.condicao);
        document.body.style.backgroundColor = detalhes.corFundo;

        divResultado.innerHTML = `
            <h2 style="text-transform: capitalize;">${dadosDTO.cidade}</h2>
            <h1 style="color: #ff8c00; margin: 0; font-size: 3rem;">
                ${detalhes.icone} ${dadosDTO.temperaturaCelsius}°C
            </h1>
            <p><strong>Condição:</strong> ${dadosDTO.condicao}</p>
            <p style="color: #555; font-style: italic;">"${dadosDTO.mensagemAmigavel}"</p>
        `;
    } catch (erro) {
        divResultado.innerHTML = `<p class='erro'>${erro.message}</p>`;
        document.body.style.backgroundColor = "#f0f8ff";
    }
}