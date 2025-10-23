// ============================================================================
// File: StatusType.cs
// Description: Booking status enum (stored as string in MongoDB)
// Author: EV Charging System Team
// Created: 2025
// ============================================================================
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace EVChargingSystem.Domain.Enums
{
    public enum StatusType
    {
        Confirmed,
        Pending,
        Completed,
        Cancelled
    }
}