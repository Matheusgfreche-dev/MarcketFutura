@{
  ViewData["Title"] = "Página Inicial";
}


<H3>Seja bem vindo!</H3>


<head>
    <meta charset="UTF-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <link rel="stylesheet"  href="Index.css" />
      <title>Formulário</title>
<style>
  .body {
background-color: rgb(63, 164, 253);

  }
.card-container {
    display: flex;
    justify-content: space-between;
    flex-wrap: wrap;
    /* Permite que os cards se movam para a linha seguinte quando não há espaço suficiente */
    margin-top: 20px;
  
  }

  .card {
    max-width: 200px;
    width: 100%;
    cursor: pointer;
    transition: transform 0.3s;
    margin-bottom: 40px;
    background-color: #ABDBCC;
  }

  .card:hover {
    transform: scale(1.05);
    outline: 2px solid blue;
  }

  .card-img-top {
    max-width: 100%;
    height: auto;
    
  }
  .buttom-carrinho {

    
  } 
  
  
</style>

</head>

<body>
  <div class="card-container">
    <div class="card">
      <img src="https://i.imgur.com/1Esb06A.jpg" align="center" class="card-img-top" alt="...">
      <div class="card-body">
        <p class="card1-text">Xiaomi mi 10t pro global version 108mp triple camera 8gb 128gb 144hz.</p>
        <button onclick="adicionarAoCarrinho(1)">Adicionar ao Carrinho</button>
      </div>
    </div>

    <div class="card">
      <img src="https://i.imgur.com/KXWEnbx.jpg" align="center" class="card-img-top" alt="...">
      <div class="card-body">
        <p class="card-text">Smart TV 4K LED 55” TCL 55P8M Android Wi-Fi - Bluetooth HDR Inteligência Artificial 3 HDMI
          2 USB
        </p>
                <button onclick="adicionarAoCarrinho(1)">Adicionar ao Carrinho</button>

      </div>
    </div>

    <div class="card">
      <img src="https://i.imgur.com/avjP706.jpg" align="center" class="card-img-top" alt="...">
      <div class="card-body">
        <p class="card-text">Console Sony Playstation 5 Digital SSD 825 GB Com Controle</p>
                <button onclick="adicionarAoCarrinho(1)">Adicionar ao Carrinho</button>

      </div>
    </div>

    <div class="card">
      <img src="https://i.imgur.com/j5s3irM.jpg" align="center" class="card-img-top" alt="...">
      <div class="card-body">
        <p class="card-text">KUNGIX Smartwatch, Pulseira de Fitness, Relógio Rastreador GPS, Relógio Esportivo para
          Android iOS</p>
                  <button onclick="adicionarAoCarrinho(1)">Adicionar ao Carrinho</button>

      </div>
    </div>

    <div class="card">
      <!-- Conteúdo do Card 5 -->
      <img src="https://i.imgur.com/qeAI8Cx.jpg" align="center" class="card-img-top" alt="...">
      <div class="card-body">
        <p class="card-text">Lenovo Ideapad Gaming 3I (15" Intel), Processador Intel® Core™ I7-12650H De 12ᵃ Geração
          -Windows 11 Home-512 GB</p>
                  <button onclick="adicionarAoCarrinho(1)">Adicionar ao Carrinho</button>

      </div>
    </div>

    <div class="card">
      <!-- Conteúdo do Card 6 -->
      <img src="https://i.imgur.com/RBHXTz1.jpg" align="center" class="card-img-top" alt="...">
      <div class="card-body">
        <p class="card-text">Bicicleta Aro 29 Sense Fun Feminina Rosa 24v Shimano</p>
                <button onclick="adicionarAoCarrinho(1)">Adicionar ao Carrinho</button>

      </div>
    </div>

    <div class="card">
      <!-- Conteúdo do Card 7 -->
      <img src="https://i.imgur.com/Oj79yYJ.jpg" align="center" class="card-img-top" alt="...">
      <div class="card-body">
        <p class="card-text">Powerslide Next Outback 150-Verkauf Offroad Skates</p>
                <button onclick="adicionarAoCarrinho(1)">Adicionar ao Carrinho</button>

      </div>
    </div>


    <div class="card">
      <!-- Conteúdo do Card 8 -->
      <img src="https://i.imgur.com/YT6l0KR.jpg" align="center" class="card-img-top" alt="...">
      <div class="card-body">
        <p class="card-text">Kit Ferramentas 129 Peças Com Maleta, Chaves E Bits, Sparta</p>
                <button onclick="adicionarAoCarrinho(1)">Adicionar ao Carrinho</button>

      </div>
    </div>

    <div class="card">
      <!-- Conteúdo do Card 8 -->
      <img src="https://i.imgur.com/nMADrQI.jpg" align="center" class="card-img-top" alt="...">
      <div class="card-body">
        <p class="card-text">Guarda Chuva Oakley Elipse Umbrella Olive Camo 2.0</p>
                <button onclick="adicionarAoCarrinho(1)">Adicionar ao Carrinho</button>

      </div>
    </div>

    <div class="card">
      <!-- Conteúdo do Card 8 -->
      <img src="https://i.imgur.com/v8POHjk.jpg" align="center" class="card-img-top" alt="...">
      <div class="card-body">
        <p class="card-text">190 Cores Cosméticos Maquiagem Paleta Set Kit melhores avaliações</p>
                <button onclick="adicionarAoCarrinho(1)">Adicionar ao Carrinho</button>

      </div>
    </div>
</body>


