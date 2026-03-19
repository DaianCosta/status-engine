using StatusEngineApi.Application.Rules;

namespace StatusEngineApi.Application.StatusEngine
{

    public class StatusEngine<T, TTransition>
        : IStatusEngine<T, TTransition>
    {
        private readonly IEnumerable<ITransitionRule<T, TTransition>> _rules;

        public StatusEngine(IEnumerable<ITransitionRule<T, TTransition>> rules)
        {
            _rules = rules;
        }

        public async Task ExecuteTransition(T entity, TTransition transition)
        {
            var rule = _rules.First(r => r.Transition.Equals(transition));

            await rule.ValidateAsync(entity);
            await rule.ApplyAsync(entity);
        }
    }
}
