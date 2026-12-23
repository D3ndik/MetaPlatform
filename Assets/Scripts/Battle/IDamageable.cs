namespace MetroPlatform
{
    //интерффейс - ссылочный тип данных, определяющий контракт, которому
    //должны соответствовать реализующие го классы или структуры
    public interface IDamageable//объявление интерфейса
    {
        void ReceiveDamage(float damage);
    }
}
