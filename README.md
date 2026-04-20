# Cofre de Senhas

Aplicativo desktop para Windows feito em `C#` com `WinForms` para guardar senhas localmente, filtrar registros e copiar a senha com um clique.

## Recursos

- Cadastro de servico, usuario e senha
- Edicao e exclusao de registros
- Filtro por servico ou usuario
- Copia da senha para a area de transferencia ao clicar na coluna da senha
- Armazenamento local criptografado com `Windows DPAPI`

## Como usar

1. Abra o executavel `CofreSenhas.exe`
2. Preencha os campos e clique em `Salvar`
3. Use o campo `Filtro` para localizar um registro rapidamente
4. Clique em `Clique para copiar` para copiar a senha

## Armazenamento

Os dados sao salvos em:

`%LocalAppData%\\CofreSenhas\\vault.dat`

O arquivo e criptografado para o usuario atual do Windows.

## Executavel

O executavel publicado fica em:

`bin/Release/net8.0-windows/win-x64/publish/CofreSenhas.exe`

Para distribuicao no GitHub, a versao empacotada pode ser anexada em uma release do repositorio.

## Desenvolvimento

### Build

```bash
dotnet build
```

### Publicacao

```bash
dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true
```
