using System;

namespace MarketPlace.Infrastructure.Persistence.Outbox;

public class OutboxEventTypeRegistry : IOutboxEventTypeRegistry
{
    private readonly Dictionary<string, Type> _eventTypeMappings;
    
    

    public OutboxEventTypeRegistry(IEnumerable<Type> eventTypes)
    {
        _eventTypeMappings = eventTypes.ToDictionary(t => t.FullName!, t => t);

    }   
     public bool TryGetType(string typeName, out Type type)
    {
        return _eventTypeMappings.TryGetValue(typeName, out type!);
    }
}
