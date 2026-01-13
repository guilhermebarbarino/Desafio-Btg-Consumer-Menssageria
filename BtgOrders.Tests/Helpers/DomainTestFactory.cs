using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using BtgOrders.Domain.Entities;

namespace BtgOrders.Tests.Helpers;

public static class DomainTestFactory
{
    public static Order CreateOrder(
        string orderId,
        string customerId,
        DateTime createdAtUtc,
        decimal total,
        IEnumerable<OrderItem> items)
    {
        var itemsList = items.ToList();

        return TryCreate<Order>(
            new object[] { orderId, customerId, createdAtUtc, total, itemsList },
            new object[] { orderId, customerId, createdAtUtc, itemsList, total },
            new object[] { orderId, customerId, createdAtUtc, total },
            new object[] { orderId, customerId }
        );
    }

    public static OrderItem CreateItem(string product, int quantity, decimal price)
    {
        return TryCreate<OrderItem>(
            new object[] { product, quantity, price },
            new object[] { product, price, quantity }
        );
    }

    private static T TryCreate<T>(params object[][] candidates)
    {
        var type = typeof(T);

        foreach (var args in candidates)
        {
            var ctor = FindCtor(type, args);
            if (ctor is null) continue;

            try
            {
                return (T)ctor.Invoke(args);
            }
            catch { }
        }

        var instance = Activator.CreateInstance(type, nonPublic: true);
        if (instance is null)
            throw new InvalidOperationException($"Não foi possível criar {type.Name} para testes.");

        return (T)instance;
    }

    private static ConstructorInfo? FindCtor(Type type, object[] args)
    {
        var ctors = type.GetConstructors(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

        foreach (var ctor in ctors.OrderByDescending(c => c.GetParameters().Length))
        {
            var ps = ctor.GetParameters();
            if (ps.Length != args.Length) continue;

            var match = true;

            for (int i = 0; i < ps.Length; i++)
            {
                if (args[i] is null) continue;
                if (!ps[i].ParameterType.IsAssignableFrom(args[i]!.GetType()))
                {
                    match = false;
                    break;
                }
            }

            if (match) return ctor;
        }

        return null;
    }
}
