using System;

namespace MarketPlace.Infrastructure.Persistence.Outbox;

public interface IOutboxEventTypeRegistry
{
  bool TryGetType(string typeName, out Type type);
}
