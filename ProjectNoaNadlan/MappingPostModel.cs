using AutoMapper;
using ProjectNoaNadlan.Core.Models;
using ProjectNoaNadlan.Models;

namespace ProjectNoaNadlan
{
    public class MappingPostModel:Profile
    {
        public MappingPostModel()
        {
            CreateMap<Asset, AssetPostModel>().ReverseMap();
            CreateMap<Broker, BrokerPostModel>().ReverseMap();
            CreateMap<PropertyOwner, PropertyOwnerPostModel>().ReverseMap();
        }
    }
}
