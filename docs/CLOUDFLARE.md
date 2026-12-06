# Cloudflare: build status on the island

**English** | [Português (Brasil)](#português-brasil)

Windows Island can show when the build of your Cloudflare site starts, finishes or fails, so you do not need to open the Cloudflare dashboard to see if it is done. It works with **Workers** (Workers Builds) and **Pages**, for **one** Worker or project. It is **off by default**.

## Set it up

1. **Find your Account ID.** In the Cloudflare dashboard, open **Workers & Pages**. The Account ID is on the right side of the page (32 letters and numbers).
2. **Create an API token** at <https://dash.cloudflare.com/profile/api-tokens> (**Create Token**, then **Create Custom Token**). Give it read access only:
   - **Workers:** a **user** token (account tokens do not work with the Builds API) with **Workers Builds Configuration** and **Workers Scripts**. Cloudflare's documentation lists *Workers Builds Configuration: Edit* for the Builds API, so that is the permission to pick; the island only reads. *Workers Scripts: Read* is used once, to find your Worker's tag from its name.
   - **Pages:** **Cloudflare Pages: Read**, on your account.
3. In Windows Island open **Settings, Activities, Games, OBS and more, Cloudflare builds** and turn it on.
   - Choose **Workers** or **Pages**.
   - Paste the **Account ID**, the **name** of the Worker or Pages project (as it appears in the dashboard) and the **API token**.
   - Choose which warnings you want: **a build starts**, **a build finishes**, **a build fails**. Each one can be turned on or off on its own.
   - **Pulsing activity while a build runs** puts the build on the island as a live activity (and, when it ends, a check mark or a cross). Turn it off if you only want the warnings.

4. Click **Test the Cloudflare connection**. It says if it works, or what is wrong (a bad token, a missing permission, a name that was not found).

If Cloudflare refuses the request (a wrong token, missing permission, or a name that does not exist), the island says so once and tries again every 5 minutes.

## What it does, and what is kept

- It asks `api.cloudflare.com` (https only) for the newest build of your Worker or project: every 30 seconds, and every 10 seconds while a build runs. It only reads; it never starts, cancels or changes anything.
- It sends your Account ID, the project name and the token (as `Authorization`), and nothing else. Nothing goes to the author of the app or anywhere but Cloudflare.
- Opening the app in the middle of a build, or after one that has finished, announces nothing old.
- The token is kept **encrypted for your Windows user** (DPAPI) in `%APPDATA%\WindowsIsland\cloudflare.dat`, never in `settings.json`. The Account ID and the project name are in `settings.json`.
- **Forget the Cloudflare data** in Settings deletes the token, the Account ID and the project name, and turns the feature off. You can also delete the token in the Cloudflare dashboard at any time.

## Português (Brasil)

O Windows Island pode mostrar quando a build do seu site na Cloudflare começa, termina ou falha, sem você precisar abrir o painel da Cloudflare. Funciona com **Workers** (Workers Builds) e **Pages**, para **um** Worker ou projeto. Vem **desligado por padrão**.

### Como configurar

1. **Ache o ID da conta.** No painel da Cloudflare, abra **Workers & Pages**. O ID da conta fica no lado direito da página (32 letras e números).
2. **Crie um token de API** em <https://dash.cloudflare.com/profile/api-tokens> (**Create Token**, depois **Create Custom Token**). Dê só permissão de leitura:
   - **Workers:** um token de **usuário** (token de conta não funciona com a API de Builds) com **Workers Builds Configuration** e **Workers Scripts**. A documentação da Cloudflare pede *Workers Builds Configuration: Edit* para a API de Builds, então é essa a permissão a escolher; a ilha só lê. *Workers Scripts: Read* é usada uma vez, para achar o tag do seu Worker pelo nome.
   - **Pages:** **Cloudflare Pages: Read**, na sua conta.
3. No Windows Island abra **Ajustes, Atividades, Jogos, OBS e mais, Builds da Cloudflare** e ligue.
   - Escolha **Workers** ou **Pages**.
   - Cole o **ID da conta**, o **nome** do Worker ou do projeto Pages (como aparece no painel) e o **token da API**.
   - Escolha os avisos: **uma build começa**, **uma build termina**, **uma build falha**. Cada um liga e desliga sozinho.
   - **Atividade pulsando enquanto uma build roda** mostra a build na ilha como atividade ao vivo (e, no fim, um check ou um X). Desligue se quiser só os avisos.

4. Clique em **Testar a conexão com a Cloudflare**. Ele diz se funcionou ou o que está errado (token inválido, falta de permissão, nome não encontrado).

Se a Cloudflare recusar o pedido (token errado, falta de permissão ou nome que não existe), a ilha avisa uma vez e tenta de novo a cada 5 minutos.

### O que faz, e o que é guardado

- Consulta `api.cloudflare.com` (só https) pela build mais recente do seu Worker ou projeto: a cada 30 segundos, e a cada 10 segundos enquanto uma build roda. Só lê; nunca inicia, cancela nem altera nada.
- Envia o ID da conta, o nome do projeto e o token (em `Authorization`), e nada mais. Nada vai para o autor do app nem para outro lugar além da Cloudflare.
- Abrir o app no meio de uma build, ou depois de uma que já terminou, não anuncia nada antigo.
- O token fica **criptografado para o seu usuário do Windows** (DPAPI) em `%APPDATA%\WindowsIsland\cloudflare.dat`, nunca no `settings.json`. O ID da conta e o nome do projeto ficam no `settings.json`.
- **Esquecer os dados da Cloudflare**, nos Ajustes, apaga o token, o ID da conta e o nome do projeto, e desliga a função. Você também pode apagar o token no painel da Cloudflare a qualquer momento.
