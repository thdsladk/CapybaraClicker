public interface ISpecification<in T>
{
    // 틀렷을 때 보여 줄 안내문.
    string ErrorMessage { get; }

    // 규칙을 지키면  true, 아니면 false.
    bool IsSatisfiedBy(T candidate);
}