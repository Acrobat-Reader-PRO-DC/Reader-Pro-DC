namespace ReaderProTools;

public sealed record MergeJob(string[] Inputs, bool CropMargins, bool CompactStreams);

public static class PdfPipeline
{
    public static MergeJob BuildBatchPlan(string[] inputs, bool cropMargins) =>
        new(inputs, cropMargins, CompactStreams: true);
}
