using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson.Serialization.Attributes;

namespace Catalog.Core.Entities;
public class BaseEntity
{
    [BsonId]
    public string Id { get; set; }
}