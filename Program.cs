using ReaderProTools;

var job = PdfPipeline.BuildBatchPlan(new[] { "draft_a.pdf", "appendix_b.pdf" }, cropMargins: true);
Console.WriteLine($"Queue={job.Inputs.Length} TargetDpi={OcrIndexer.DefaultScanDpi} SigAlg={SignatureVault.DigestAlgorithm}");
