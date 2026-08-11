using AutoMapper;
using Nadlan.Core.DTO;
using ProjectNoaNadlan.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nadlan.Core
{
    public class MapingProfile:Profile
    {
        MapingProfile()
        {
            CreateMap<Asset, AssetDTO>().ReverseMap();
            CreateMap<Broker, BrokerDTO>().ReverseMap();
            CreateMap<PropertyOwner, PropertyOwnerDTO>().ReverseMap();
        }
        
    }
}
