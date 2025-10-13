using UnityEngine;

namespace CompleteProject
{
    public interface IFactory
    {
        GameObject FactoryMethod(int tag);
    }
}
