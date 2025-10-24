// ============================================================================
// File: PhysicalSlotsFlexibleSerializer.cs
// Description: Allows ChargingStation.PhysicalSlots to deserialize from either
//              an Int32 (legacy: "PhysicalSlots": 4) OR an array of objects.
// Author: EV Charging System Team
// Created: 2025
// ============================================================================
using System;
using System.Collections.Generic;
using System.Linq;
using EVChargingSystem.Domain.Entities;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;

namespace EVChargingSystem.Infrastructure.Serialization
{
    public sealed class PhysicalSlotsFlexibleSerializer
        : SerializerBase<List<StationPhysicalSlot>>
    {
        public override List<StationPhysicalSlot> Deserialize(
            BsonDeserializationContext context,
            BsonDeserializationArgs args)
        {
            var reader = context.Reader;
            var t = reader.GetCurrentBsonType();

            // Legacy shape: "PhysicalSlots": 4
            if (t == BsonType.Int32 || t == BsonType.Int64)
            {
                var n = t == BsonType.Int64 ? (int)reader.ReadInt64() : reader.ReadInt32();
                if (n < 0) n = 0;

                // Materialize defaults 1..n (keeps your current code working)
                return Enumerable.Range(1, n)
                    .Select(i => new StationPhysicalSlot
                    {
                        Number = i,
                        IsActive = true,
                        Label = $"Slot-{i}",
                        ConnectorType = null,
                        MaxKw = null
                    })
                    .ToList();
            }

            // New shape: "PhysicalSlots": [{...}, {...}]
            if (t == BsonType.Array)
            {
                var list = new List<StationPhysicalSlot>();
                reader.ReadStartArray();
                while (reader.ReadBsonType() != BsonType.EndOfDocument)
                {
                    var item = BsonSerializer.Deserialize<StationPhysicalSlot>(reader);
                    list.Add(item);
                }
                reader.ReadEndArray();
                return list;
            }

            if (t == BsonType.Null)
            {
                reader.ReadNull();
                return new List<StationPhysicalSlot>();
            }

            throw new FormatException(
                $"Unsupported BsonType for PhysicalSlots: {t}");
        }

        public override void Serialize(
            BsonSerializationContext context,
            BsonSerializationArgs args,
            List<StationPhysicalSlot> value)
        {
            // Always write the modern, array-of-objects shape
            value ??= new List<StationPhysicalSlot>();
            context.Writer.WriteStartArray();
            foreach (var s in value)
            {
                BsonSerializer.Serialize(context.Writer, s);
            }
            context.Writer.WriteEndArray();
        }
    }
}