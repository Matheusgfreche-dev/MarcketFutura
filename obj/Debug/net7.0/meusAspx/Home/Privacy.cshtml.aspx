@{
    ViewData["Title"] = "Meu Carrinho";
}
<h3>@ViewData["Title"]</h3>

<Style>
    .Botoes {
        align-items: center;

    }

    .carrinho {
        display: inline-block;
        padding: 10px 20px;
        font-size: 16px;
        text-align: center;
        text-decoration: none;
        cursor: pointer;
        border: 2px solid #000000;
        border-radius: 5px;
        color: #000000;
        background-color: #ABDBCC;
        transition: background-color 0.3s ease, color 0.3s ease;
    }

    .card {
        max-width: 200px;
        width: 100%;
        cursor: pointer;
        transition: transform 0.3s;
        margin-bottom: 40px;
        background-color: #ABDBCC;
        border-right: 20px;
    }

    .card-container {
        display: flex;
        justify-content: flex-start;
        flex-wrap: wrap;
        /* Permite que os cards se movam para a linha seguinte quando não há espaço suficiente */
        margin-top: 20px;

    }
</Style>

<div>


    <div class="Botoes">
        <BUtton class="carrinho">Adicionar</Button>
        <BUtton class="carrinho">Excluir</Button>
        <button class="carrinho">Consultar meu carrinho</button>
        <button class="carrinho">Atualizar</button>
    </div>

</div>

<div class="card-container">
    <div class="card">
        <!-- Conteúdo do Card 5 -->
        <img src="https://i.imgur.com/qeAI8Cx.jpg" align="center" class="card-img-top" alt="...">
        <div class="card-body">
            <p class="card-text">Lenovo Ideapad Gaming 3I (15" Intel), Processador Intel® Core™ I7-12650H De 12ᵃ Geração
                -Windows 11 Home-512 GB</p>

        </div>
    </div>
    <div class="card">
        <img src="https://i.imgur.com/1Esb06A.jpg" align="center" class="card-img-top" alt="...">
        <div class="card-body">
            <p class="card1-text">Xiaomi mi 10t pro global version 108mp triple camera 8gb 128gb 144hz.</p>
        </div>
    </div>
</div>
