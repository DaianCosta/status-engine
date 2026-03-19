namespace StatusEngineApi.Application.Rules
{
    public interface ITransitionRule<T, TTransition>
    {
        TTransition Transition { get; }

        Task ValidateAsync(T entity);
        Task ApplyAsync(T entity);
    }
}
