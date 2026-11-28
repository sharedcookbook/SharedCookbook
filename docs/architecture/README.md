# Architecture

Design notes and tradeoffs that are not obvious from reading a single file. Feature-specific flows live in [features/](../features/).

| Doc | Topic |
|-----|--------|
| [c4-model.md](./c4-model.md) | C4 diagrams of the whole product (API, mobile app, website) and the external systems it depends on |
| [application-user.md](./application-user.md) | Why `ApplicationUser` lives in Infrastructure instead of Domain |
| [mediator-and-pipeline.md](./mediator-and-pipeline.md) | In-house mediator, pipeline order, domain event dispatch |
