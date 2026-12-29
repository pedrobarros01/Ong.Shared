# Ong-Shared

Biblioteca compartilhada do projeto **SC (Solidarity Connection)**.

Este repositório centraliza os contratos de eventos usados na comunicação assíncrona entre os microsserviços. A ideia é manter uma única definição dos eventos publicados e consumidos via RabbitMQ/MassTransit, evitando duplicação de classes em cada serviço.

## Eventos disponíveis

- `DoacaoEnviadaEvent`: publicado pela Ong API quando a campanha recebe um evento de doação.

## Como adicionar como submódulo

Na raiz do projeto que irá consumir os contratos, execute:

```bash
git submodule add https://github.com/pedrobarros01/Ong.Shared.git src/submodule/Ong.Shared
git submodule update --init --recursive
```

Depois, referencie o projeto `Ong.Shared.csproj` no `.csproj` do serviço consumidor:

```xml
<ItemGroup>
  <ProjectReference Include="..\submodule\Ong.Shared\Ong.Shared.csproj" />
</ItemGroup>
```

Ajuste o caminho do `ProjectReference` conforme a localização do `.csproj` que está fazendo a referência.

## Como clonar um projeto que usa este submódulo

Ao clonar um repositório que já possui o `Ong-Shared` como submódulo:

```bash
git clone --recurse-submodules <url-do-repositorio>
```

Se o projeto já foi clonado sem os submódulos:

```bash
git submodule update --init --recursive
```

## Como atualizar o submódulo

Para buscar a versão mais recente do `Ong-Shared` dentro de um projeto consumidor:

```bash
git submodule update --remote src/submodule/Ong.Shared
```

Depois disso, faça commit no projeto consumidor para registrar a nova revisão do submódulo.
