# 🏦 Trabalho Prático 1 – Algoritmo do Banqueiro

## 📌 Introdução

O gerenciamento de recursos é um dos principais desafios em sistemas operacionais, especialmente em ambientes com múltiplos processos ou threads concorrentes. Quando diversos processos competem por recursos limitados, podem ocorrer problemas como condições de corrida e deadlocks.

O **Algoritmo do Banqueiro**, proposto por Edsger Dijkstra, é uma técnica utilizada para evitar deadlocks, garantindo que o sistema sempre permaneça em um estado seguro antes de conceder recursos a um processo. Esse algoritmo analisa previamente se a alocação de recursos permitirá que todos os processos sejam finalizados.

O objetivo deste trabalho é implementar uma simulação do Algoritmo do Banqueiro utilizando programação multithread, abordando conceitos como concorrência, sincronização e controle de acesso a recursos compartilhados.

---

## ⚙️ Desenvolvimento

### 📊 Estruturas de Dados

Para representar o estado do sistema, foram utilizadas as seguintes estruturas:

- **available**: vetor que indica a quantidade disponível de cada tipo de recurso  
- **maximum**: matriz que define a demanda máxima de cada cliente  
- **allocation**: matriz que mostra os recursos atualmente alocados  
- **need**: matriz que representa os recursos ainda necessários para cada cliente  

A relação entre essas estruturas é dada por:

```text
need = maximum - allocation