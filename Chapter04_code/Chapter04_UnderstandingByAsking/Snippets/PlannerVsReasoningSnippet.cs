namespace Chapter04_Understanding.Snippets;

// Mirrors the "Planners Versus Reasoning Models" section. Rather than pull in a
// planner package, this shows the decision as code: route to an explicit,
// auditable planner path when steps must be reviewable, and to a reasoning
// model when only the final answer matters.
public static class PlannerVsReasoningSnippet
{
    public enum Approach
    {
        // Explicit, inspectable plan executed step by step in your application.
        Planner,

        // The model reasons internally and returns only the final result.
        ReasoningModel
    }

    // A tiny decision helper capturing the framework from the chapter: the single
    // most important question is whether the reasoning must be auditable.
    public static Approach Choose(bool reasoningMustBeAuditable, bool costPerCallIsCritical)
    {
        // Auditability is the deciding factor: if a reviewer must see each step,
        // an explicit planner is the only option that satisfies the requirement.
        if (reasoningMustBeAuditable)
        {
            return Approach.Planner;
        }

        // Otherwise a reasoning model removes orchestration work; the higher
        // per-call cost is usually acceptable when the steps need not be shown.
        return costPerCallIsCritical ? Approach.Planner : Approach.ReasoningModel;
    }

    // Maps the chosen approach to a model id, illustrating that the selection is
    // ultimately just configuration in your application.
    public static string ModelFor(Approach approach) => approach switch
    {
        Approach.Planner => "gpt-4.1",        // paired with an explicit plan
        Approach.ReasoningModel => "o3-mini", // internal reasoning, hidden steps
        _ => "gpt-4.1"
    };
}
