# Entity Relationship Diagram

```mermaid
erDiagram
  COMPANY ||--o{ APP_USER : owns
  COMPANY ||--o{ PRODUCT : owns
  COMPANY ||--o{ PRODUCT_CATEGORY : owns
  COMPANY ||--o{ WAREHOUSE : owns
  COMPANY ||--o{ SUPPLIER : owns
  COMPANY ||--o{ CUSTOMER : owns
  COMPANY ||--o{ PURCHASE_ORDER : owns
  COMPANY ||--o{ SALES_ORDER : owns
  PRODUCT_CATEGORY ||--o{ PRODUCT : classifies
  WAREHOUSE ||--o{ STOCK_BALANCE : stores
  PRODUCT ||--o{ STOCK_BALANCE : counted_as
  WAREHOUSE ||--o{ STOCK_MOVEMENT : records
  PRODUCT ||--o{ STOCK_MOVEMENT : moved
  SUPPLIER ||--o{ PURCHASE_ORDER : supplies
  CUSTOMER ||--o{ SALES_ORDER : places
  PURCHASE_ORDER ||--o{ PURCHASE_ORDER_LINE : contains
  SALES_ORDER ||--o{ SALES_ORDER_LINE : contains
```

Every tenant-owned table carries `CompanyId`; composite unique indexes protect SKU, warehouse code, and warehouse/product balance uniqueness within each company.
