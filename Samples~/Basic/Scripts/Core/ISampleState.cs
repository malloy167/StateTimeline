namespace StateTimeline.Samples.Basic.Core
{
    public interface ISampleState<TStateId>
    {
        TStateId Id { get; }
        string Name { get; }
        void Enter();
        void Tick(float deltaTime);
        void Exit();
    }
}
