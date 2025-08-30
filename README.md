# Este é um projeto simples que visa exercitar a criação de um CRUD (Create, Read, Update, Delete) utilizando VB.NET, ASP.NET Web Forms e SQL Server.
# O projeto foi desenvolvido como prática para reforçar conceitos de: conexões de aplicações web com banco de dados, manipulação de dados via CRUD, utilização do Web Forms no ASP.Net e a estrutura básica de aplicações em VB.NET.

Tela Básica do Projeto:

<img width="1279" height="528" alt="image" src="https://github.com/user-attachments/assets/5c9cf51e-c16a-4390-95e4-f632f48919eb" />


## Cadastro de Produto:
### Preencha os seguintes campos:

<ul>
<li>Id: Informe o Id do Produto</li>
<li>Nome: Informe o nome do produto</li>
<li>Descrição: Informe a descrição do produto</li>
  <li>Preço: Informe o preço do produto</li>
  <li>Quantidade: Informe a quantidade do produto</li>
</ul>
Clique em 'Gravar';

<img width="1297" height="502" alt="image" src="https://github.com/user-attachments/assets/dd75ca4f-ff0a-4b31-af49-eb9753cfdf3c" />

Uma mensagem de confirmação será exibida, clique em 'Ok';

<img width="160" height="133" alt="image" src="https://github.com/user-attachments/assets/b37ca0fb-23df-4981-8940-1f13eec3ab7d" />

A tabela será atualizada com o novo registro;
<img width="1315" height="524" alt="image" src="https://github.com/user-attachments/assets/8f552281-0f0c-4115-89c1-c6a92ac4ffb3" />


## Atualização de Produto
### Preencha os seguintes campos:
<ul>
<li>Id: Informe o Id do Produto</li>
<li>Nome: Informe o nome do produto</li>
<li>Descrição: Informe a descrição do produto</li>
  <li>Preço: Informe o preço do produto</li>
  <li>Quantidade: Informe a quantidade do produto</li>
</ul>
Clique em 'Atualizar';

<img width="1304" height="506" alt="image" src="https://github.com/user-attachments/assets/70db1866-63d1-450d-9797-6e7019090513" />

Uma mensagem de confirmação será exibida, clique em 'Ok';



<img width="171" height="133" alt="image" src="https://github.com/user-attachments/assets/3a9e90de-2838-492a-9ef3-8165d58deb58" />

A tabela será atualizada com a mudança no registro;

<img width="1327" height="513" alt="image" src="https://github.com/user-attachments/assets/3eb22c50-a74b-4b90-82b0-1c82b4411736" />

## Deletar Produto
### Preencha os seguintes campos:
<ul>
<li>Id: Informe o Id do Produto que deseja deletar</li>
</ul>
Clique em 'Deletar';
<img width="1363" height="567" alt="image" src="https://github.com/user-attachments/assets/db4c55e8-c566-40c9-b51f-5e88be8ad522" />

Uma mensagem de confirmação será exibida, clique em 'Ok';

<img width="163" height="133" alt="image" src="https://github.com/user-attachments/assets/774ec6ab-0384-46df-b8fd-b72bc8d06648" />

A tabela será atualizada sem o registro deletado;
<img width="1306" height="548" alt="image" src="https://github.com/user-attachments/assets/162c27d4-d082-4994-9298-6527dde341d2" />

## Buscar Produto por ID
### Preencha os seguintes campos:
<ul>
<li>Id: Informe o Id do Produto que deseja buscar</li>
</ul>
Clique em 'Procurar';
<img width="1340" height="534" alt="image" src="https://github.com/user-attachments/assets/183b3e46-b883-492a-b312-42ffe520cc08" />
O site irá trazer o registro desejado;
<img width="1436" height="560" alt="image" src="https://github.com/user-attachments/assets/a1334e68-9b78-46a4-bd03-10ff43f6990a" />


## Passos para Baixar: 


<ol>
  <li>Clone o repositório
  git clone https://github.com/seu-usuario/seu-repositorio.git
  </li>
  <li>
Abra o projeto no Visual Studio
  </li>
  <li> Configure a string de conexão no Web.config
<connectionStrings>
    add name="ConexaoCrud" 
         connectionString="Data Source=SEU_SERVIDOR;Initial Catalog=SEU_BANCO;User ID=USUARIO;Password=SENHA" 
         providerName="System.Data.SqlClient" / 
</connectionStrings>
  </li>
      <li>
    Execute o projeto pelo Visual Studio (IIS Express ou servidor configurado)
      </li>
</ol>

  


