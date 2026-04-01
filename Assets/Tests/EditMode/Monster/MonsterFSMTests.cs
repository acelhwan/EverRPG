using NUnit.Framework;
using AcelRPG.Monster;

namespace AcelRPG.Tests.Monster
{
    public class MonsterFSMTests
    {
        [Test]
        public void InitialState_Is_Idle()
        {
            var fsm = new MonsterStateMachine();
            Assert.AreEqual(MonsterState.Idle, fsm.CurrentState);
        }

        [Test]
        public void Transition_Idle_To_Chase()
        {
            var fsm = new MonsterStateMachine();
            fsm.TransitionTo(MonsterState.Chase);
            Assert.AreEqual(MonsterState.Chase, fsm.CurrentState);
        }

        [Test]
        public void Transition_Fires_OnStateChanged()
        {
            var fsm = new MonsterStateMachine();
            MonsterState? newState = null;
            fsm.OnStateChanged += (from, to) => newState = to;
            fsm.TransitionTo(MonsterState.Chase);
            Assert.AreEqual(MonsterState.Chase, newState);
        }

        [Test]
        public void Transition_Same_State_Does_Nothing()
        {
            var fsm = new MonsterStateMachine();
            bool changed = false;
            fsm.OnStateChanged += (from, to) => changed = true;
            fsm.TransitionTo(MonsterState.Idle);
            Assert.IsFalse(changed);
        }
    }
}
