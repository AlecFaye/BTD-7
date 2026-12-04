namespace Assets.Game.Enemy
{
    public interface IDamageable
    {
        public void TakeDamage(int damage);
        public UnityEngine.Transform GetTransform();
    }
}
