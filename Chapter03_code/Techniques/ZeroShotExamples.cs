namespace PromptEngineering.Techniques;

public static class ZeroShotExamples
{
    public static string ClassificationPrompt =>
        @"You are a pop-culture movie expert.
        
Classify the following movie quote as: Action, Sci-Fi, or Drama.
Respond with only one word: the classification.

Quote: ""I'll be back."" -> Action
Quote: ""May the Force be with you."" -> Sci-Fi
Quote: ""Frankly, my dear, I don't give a damn."" -> Drama

Quote: {quote}";

    public static string TranslationPrompt =>
        @"Translate the following English text to Spanish.
Return only the translated text, nothing else.

Text: {text}";

    public static string SummarizationPrompt =>
        @"Summarize the following article in exactly 2 sentences.
Do not add any commentary.

Article: {article}";
}
