# Mu Rising Launcher

Launcher Windows leve. O executável contém a interface e busca os pacotes no GitHub quando necessários.

## Distribuição

- `setup/Mu-Rising-Setup.exe` baixa o launcher publicado, confere seu SHA-256 e cria um atalho na área de trabalho.
- `launcher/Mu-Rising.exe` é a versão portátil da interface.
- `packages-manifest.json` descreve as versões e hashes dos pacotes.
- `packages/` contém BepInExPack V Rising, plugins nativos, plugins opcionais da comunidade e imagens de captura. O ZIP de cards é dividido em partes e remontado no cache local.
- `launcher-manifest.json` informa a versão e o hash do launcher para a atualização automática com confirmação.

O endereço de distribuição está em `DistributionBase` no código. Ele aponta para a branch `launcher-distribution` deste repositório. Para migrar, altere também o endereço em `src/Setup.cs` e reconstrua.

## Compilar

Em Windows x64 com .NET Framework 4.x e seu compilador C# instalado:

```powershell
./Build.ps1
```

O script gera os executáveis e o manifesto do launcher. A interface usa Microsoft Edge em janela própria. O jogo é localizado nas bibliotecas Steam. A opção Jogar abre o V Rising pela Steam.

## Publicar alterações

1. Atualize o ZIP correspondente em `packages/` e os campos `version`, `sha256` e `parts` de `packages-manifest.json`. Mantenha cada arquivo abaixo do limite de tamanho do GitHub. Para arquivos divididos, concatene as partes na ordem listada antes de calcular o hash completo.
2. Para alterações no launcher, incremente a versão em `src/Launcher.cs`, ajuste a versão exibida em `ui/index.html` e em `Build.ps1`, e execute o build.
3. Faça commit dos arquivos e publique a branch de distribuição. O manifesto do launcher deve apontar para o executável da mesma versão.

Os pacotes ficam em cache em `%LOCALAPPDATA%/MURisingLauncher/PackageCache`. Alterações nos arquivos nativos e nos cards são sincronizadas ao abrir quando a versão do pacote muda. Plugins opcionais podem ser instalados pela categoria correspondente. O launcher exige acesso de escrita à pasta do jogo para instalar mods.

Não inclua credenciais, tokens ou arquivos pessoais nos pacotes publicados. Verifique os direitos de redistribuição dos plugins de terceiros antes de publicar.
