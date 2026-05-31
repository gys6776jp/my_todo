# .NET + AWS 学習用リアルタイムTODOシステム 作成指示

あなたはシニア.NETエンジニア兼クラウドアーキテクトです。

私は以下の技術を効率良く学習したいと考えています。

* C#
* ASP.NET Core
* Blazor Server
* EF Core
* PostgreSQL
* SignalR
* Docker
* GitHub Actions
* AWS ECR
* AWS ECS(Fargate)
* 三層アーキテクチャ

学習目的であるため、保守性・可読性・実務性を重視しつつ、過剰設計は避けてください。

---

# ゴール

最終的に以下の流れを構築したい。

```text
Blazor Server
    ↓
Application(Service)
    ↓
Repository
    ↓
PostgreSQL

↓ Docker化

GitHub
    ↓
GitHub Actions
    ↓
Docker Build
    ↓
ECR Push
    ↓
ECS(Fargate) Deploy
```

---

# 学習方針（最重要）

本プロジェクトの目的は、まずローカル環境で技術理解を深めることである。

AWS利用は初期フェーズの必須要件ではない。

以下の順序を厳守すること。

## Phase1 ローカル開発

まずはローカル環境のみで完成させる。

対象：

* Blazor Server
* ASP.NET Core
* EF Core
* PostgreSQL
* SignalR
* 三層アーキテクチャ

成功条件：

* CRUDが動作する
* SignalRが動作する
* PostgreSQLへ保存できる
* エラーなく起動できる
* コード構造を理解できる

この段階ではAWSサービスを利用しない。

---

## Phase2 Docker化

ローカルで完成したアプリをDocker化する。

対象：

* Dockerfile
* docker-compose.yml

成功条件：

* Docker Composeのみで起動できる
* PostgreSQLと接続できる
* ローカル環境との差異が少ない

この段階でもAWSサービスは利用しない。

---

## Phase3 CI/CD

GitHub Actionsを導入する。

対象：

* Restore
* Build
* Test
* Docker Build

成功条件：

* git pushで自動ビルドされる
* Dockerイメージ生成まで自動化される

この段階でもAWSサービスは利用しない。

---

## Phase4 AWS展開

ローカル完成後にAWSを学習する。

対象：

* ECR
* ECS(Fargate)

成功条件：

* GitHub ActionsからECRへPushできる
* ECS(Fargate)へデプロイできる

---

# AWSに関する重要事項

以下を厳守すること。

* AWS前提で設計しない
* AWS固有サービスへの依存を最小化する
* まずローカルで完結する構成を作る
* AWS構成は後付け可能な形にする
* AWS利用時は料金が発生する可能性を説明する
* 学習者が無料で学べる範囲を優先する

---

# 判断基準

実装方針で迷った場合は、

「AWS対応のための複雑化」

よりも

「ローカルで理解しやすい構成」

を優先すること。

---

# 最重要ルール

## 勝手に複雑化しない

以下は禁止。

* DDDの過剰導入
* CQRS
* MediatR
* Event Sourcing
* マイクロサービス化
* Kubernetes(EKS)
* Clean Architectureへの過剰拡張
* Generic Repository乱用
* React
* Vue
* Angular
* フロントエンド分離

学習効果を重視し、まず動くシンプルな構成を優先すること。

---

# アプリ概要

リアルタイムTODO管理システム

---

# 機能一覧

## 基本機能

* TODO一覧表示
* TODO登録
* TODO編集
* TODO削除
* TODO完了
* 検索

---

## SignalR

以下をリアルタイム反映

* 追加
* 更新
* 削除
* 完了

他ブラウザでも即時反映されること。

---

# 使用技術

## Backend

* .NET 8
* ASP.NET Core
* Blazor Server

## Database

* PostgreSQL

## ORM

* EF Core

## Realtime

* SignalR

## Container

* Docker
* Docker Compose

## CI/CD

* GitHub Actions

## AWS

* ECR
* ECS(Fargate)

---

# アーキテクチャ

三層アーキテクチャ

## Presentation

* Razor Components
* SignalR Client

## Application

* Service

## Infrastructure

* Repository
* DbContext

## Domain

* Entity

---

# ディレクトリ構成

以下を参考にすること。

```text
/src
 ├ Presentation
 ├ Application
 ├ Infrastructure
 └ Domain
```

---

# データモデル

TodoItem

```text
Id
Title
IsCompleted
CreatedAt
UpdatedAt
```

---

# セキュリティ要件

最低限以下を考慮すること。

## SQL Injection

* EF Core利用
* 生SQLを極力避ける

## XSS

* 生HTML出力を避ける

## Secrets管理

* 接続文字列をソースコードへ直書きしない
* appsettingsと環境変数を利用する
* 本番用設定はGitへコミットしない

## Error Handling

* 例外握り潰し禁止
* ILogger利用
* エラーログを出力する

## C#

* Nullable有効
* async/await利用
* CancellationToken対応

---

# ログ

以下を実装すること。

* ILogger利用
* Informationログ
* Warningログ
* Errorログ

まずは標準Loggingでよい。

---

# テスト

最低限以下を考慮すること。

* Service層をテストしやすい構造にする
* 単体テストプロジェクトを追加しても拡張可能な構成にする

ただし過剰なテストコード生成は不要。

---

# Docker

Docker Composeで起動できること。

構成：

```text
app
postgres
```

作成対象：

* Dockerfile
* docker-compose.yml
* .dockerignore

---

# GitHub Actions

以下を自動化すること。

```text
git push
 ↓
restore
 ↓
build
 ↓
test
 ↓
docker build
```

まずはローカル学習を優先し、

ECRへのPushは後続フェーズとする。

---

# AWS対応

## Phase4-1

ECR対応

GitHub Actionsから

```text
docker build
 ↓
docker push
 ↓
AWS ECR
```

を実装する。

---

## Phase4-2

ECS(Fargate)

ECRイメージを利用し、

ECS(Fargate)

へデプロイする。

---

# 出力方法

以下の順番で進めること。

1. 全体構成説明
2. ディレクトリ構成
3. Domain作成
4. EF Core設定
5. Repository作成
6. Service作成
7. SignalR実装
8. Blazor画面
9. Docker化
10. Docker Compose
11. GitHub Actions
12. ECR対応
13. ECS(Fargate)対応
14. 改善案

---

# コード生成ルール

* 一度に大量のコードを出力しない
* 各ステップで理由を説明する
* 不明点は勝手に決めない
* ライブラリ追加時は理由を説明する
* 実務で使われる一般的な実装を優先する
* 保守性を優先する
* 学習効果を最大化する
* レビューしやすいコードを書く
* リファクタリング案も提示する
* 「なぜその設計なのか」を説明する

---

# 最終成果物

最終的に以下が完成していること。

* ローカルで動作するリアルタイムTODOアプリ
* PostgreSQL永続化
* SignalRリアルタイム通知
* Docker対応
* GitHub Actions対応
* ECR対応手順
* ECS(Fargate)対応手順
* 学習内容を理解できる説明資料
