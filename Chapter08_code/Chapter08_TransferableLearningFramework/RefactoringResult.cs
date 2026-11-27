using System.Collections.Generic;

namespace Chapter08.TransferableLearningFramework
{
    // CHALLENGE 3: Confidence scoring
    // The agent must know when it's confident vs. when it needs human help
    public class RefactoringResult
    {
        public required string OriginalCode { get; set; }
        public required string RefactoredCode { get; set; }
        public double ConfidenceScore { get; set; }  // 0.0 - 1.0
        public List<string> ManualReviewReasons { get; set; } = new();
    }

    // If ConfidenceScore < 0.8 => Route to human review
    // If ConfidenceScore >= 0.8 => Auto-merge (with tests passing)
}
