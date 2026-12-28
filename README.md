# Prezao Free Monitor 2.0

Aplicativo auxiliar independente em C# / .NET MAUI, destinado a Android. O pacote é `br.com.prezaofree.monitor`.

## Instalação
Em Actions, abra a compilação mais recente bem-sucedida de **Prezao Free APK Builder**. Baixe **PrezaoFree-APK**, extraia o ZIP e instale o APK. Se a instalação da versão anterior não puder ser atualizada por diferença de assinatura de teste, desinstale somente o Monitor (isso apaga os dados locais dele) e instale o novo APK. Não desinstale o Prezão Free original.

## Recursos
- Atividade Android inicializável na lista de aplicativos.
- Serviço de acessibilidade opcional que recebe somente mudanças de janela do pacote br.com.mobicare.clarofree, sem consultar conteúdo da tela e sem executar gestos.
- Último horário de evento armazenado localmente; não é confirmação de anúncio nem de visualização.
- Abertura manual do aplicativo original.
- Temporizador manual de 1–120 minutos com lembrete local, se notificações estiverem permitidas. O Android pode atrasar o lembrete; ele não detecta o fim de anúncios e não é reagendado após reinicialização.
- Nenhuma automação ou recompensa, nenhum dado enviado a servidores.

## Compilar e testar
Acione a workflow no GitHub Actions ou faça push em main. A workflow compila, valida a assinatura e verifica a atividade inicializável no APK. O teste final precisa ser feito em um dispositivo Android. A assinatura de teste pode mudar entre execuções em máquinas diferentes; não é uma chave de produção.
