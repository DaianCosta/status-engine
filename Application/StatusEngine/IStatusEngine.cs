namespace StatusEngine.Application.StatusEngine
{
    public interface IStatusEngine<T, TTransition>
    {
        Task ExecuteTransition(T entity, TTransition transition);
    }
}
