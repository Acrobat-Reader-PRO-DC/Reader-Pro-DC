# Reader-Pro-DC

Cross-workflow document processing suite for **Reader Pro DC** v26.001.21782—focused on offline PDF assembly, OCR text extraction, interactive AcroForm validation, margin cropping, and cryptographic certificate workflows.

<p align="center">
<img width="256" height="256" alt="images1" src="https://github.com/user-attachments/assets/fffde11f-a6e2-4b7f-b235-33708bc44829" />
<img width="547" height="365" alt="images2" src="https://github.com/user-attachments/assets/8a18742e-ba12-4d30-83d9-8af5c90289b3" />
<img width="800" height="640" alt="images3" src="https://github.com/user-attachments/assets/0e4e7039-384a-4336-96dc-751ae79951a3" />


## Document Assembly and OCR Pipeline
- **Page manipulation**: split ranges, merge multi-part PDFs, optimize object streams, and export clean DOCX structures via [`PdfPipeline.cs`](files/PdfPipeline.cs).
- **Searchable OCR indexer**: builds PDF/A-ready text layers from rasterized document scans through [`OcrIndexer.cs`](files/OcrIndexer.cs).

<p align="center">
<img width="800" height="548" alt="images4" src="https://github.com/user-attachments/assets/3371f544-dadf-4590-bae2-e52909e2821b" />
<img width="646" height="154" alt="images5" src="https://github.com/user-attachments/assets/8bff6739-2a5c-4ba8-a922-02cfbb65f273" />


## Signature Certificates and Redaction Bounds
1. Validate PFX/X.509 signature timestamps and inspect AcroForm field locks offline inside [`SignatureVault.cs`](files/SignatureVault.cs).
2. Inspect `.NET 8` project targets in [`ReaderProTools.csproj`](files/ReaderProTools.csproj).
<img width="516" height="387" alt="images7" src="https://github.com/user-attachments/assets/417e1447-3e27-45cd-94c6-cbf094e43041" />
<img width="504" height="204" alt="images8" src="https://github.com/user-attachments/assets/7acfe6e0-87c2-4abd-b459-9090a2aa740a" />
