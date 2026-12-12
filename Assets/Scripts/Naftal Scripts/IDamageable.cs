// Written by Naftal

namespace TrashIsland
{
    // Anything that can take damage, such as the player or an enemy.
    // Code that deals damage only needs this interface, so it doesn't care what it is hitting.
   
    public interface IDamageable
    {
        void TakeDamage(int damage);
    }
}