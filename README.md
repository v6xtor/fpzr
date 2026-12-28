# FPZR Lab 3.0

Aplicativo Android independente em C# / .NET MAUI (.NET 10), pacote `br.com.prezaofree.monitor`.
A tela principal não consulta acessibilidade nem abre aplicativos externos.

## Instalar no Android 16
1. Abra [Actions](https://github.com/v6xtor/fpzr/actions), selecione a execução desta versão e espere os testes terminarem.
2. Baixe o artefato **PrezaoFree-APK**, extraia o ZIP e abra **FPZR-Lab-3.0.apk**.
3. Se necessário, permita a instalação de apps desconhecidos para o navegador/gerenciador de arquivos e revogue depois.
4. Se o Android recusar uma atualização por assinatura diferente, desinstale apenas o antigo Monitor/FPZR Lab (isso apaga seus dados locais). Não desinstale o aplicativo original.
5. Abra **FPZR Lab** na lista de aplicativos.

## Simulador
Inicie a simulação: três prévias fictícias duram três segundos cada, fecham automaticamente dentro da tela, e somam dez pontos fictícios por conclusão. É possível interromper ou reiniciar. Sair da tela ou colocar a janela em segundo plano interrompe a execução. Não há SDK de anúncios, comunicação com servidores ou moedas reais. Acessibilidade não é necessária.

As ferramentas manuais antigas permanecem em uma tela separada: monitor de mudanças de janela optativo, atalho de abertura manual e temporizador manual. Elas não executam ações no aplicativo original.

## Compilação e validação
A workflow compila APK assinado para teste, verifica assinatura e launcher, instala em emulador Android 16 (API 36), abre a tela, inicia o simulador e verifica a conclusão dos três testes. A assinatura de teste pode diferir entre builds, e ainda é necessário validar em aparelho físico.

Para compilar localmente: instale SDK .NET 10, JDK 17 e SDK Android; rode `dotnet workload install maui-android` e `dotnet publish PrezaoFree.csproj -f net10.0-android -c Release -p:AndroidPackageFormats=apk`.
