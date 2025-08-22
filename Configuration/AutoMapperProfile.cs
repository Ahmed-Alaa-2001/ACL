using AutoMapper;
using ACL.Models;
using ACL.DTOs;

namespace ACL.Configuration
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<Permission, PermissionDto>();
            CreateMap<CreatePermissionDto, Permission>();
            CreateMap<UpdatePermissionDto, Permission>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<PermissionGroup, PermissionGroupDto>()
                .ForMember(dest => dest.Permissions, opt => opt.MapFrom(src =>
                    src.PermissionGroupPermissions.Select(pgp => pgp.Permission)));
            CreateMap<CreatePermissionGroupDto, PermissionGroup>();
            CreateMap<UpdatePermissionGroupDto, PermissionGroup>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<UserGroup, UserGroupDto>()
                .ForMember(dest => dest.Users, opt => opt.MapFrom(src =>
                    src.UserUserGroups.Select(uug => uug.User)))
                .ForMember(dest => dest.Permissions, opt => opt.MapFrom(src =>
                    src.UserGroupPermissions.Select(ugp => ugp.Permission)))
                .ForMember(dest => dest.PermissionGroups, opt => opt.MapFrom(src =>
                    src.UserGroupPermissionGroups.Select(ugpg => ugpg.PermissionGroup)));
            CreateMap<CreateUserGroupDto, UserGroup>();
            CreateMap<UpdateUserGroupDto, UserGroup>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<User, UserDto>()
                .ForMember(dest => dest.DirectPermissions, opt => opt.MapFrom(src =>
                    src.UserPermissions.Select(up => up.Permission)))
                .ForMember(dest => dest.PermissionGroups, opt => opt.MapFrom(src =>
                    src.UserPermissionGroups.Select(upg => upg.PermissionGroup)))
                .ForMember(dest => dest.UserGroups, opt => opt.MapFrom(src =>
                    src.UserUserGroups.Select(uug => uug.UserGroup)))
                .ForMember(dest => dest.EffectivePermissions, opt => opt.MapFrom(src =>
                    src.UserPermissionIndexes.Select(upi => upi.PermissionName)));
            CreateMap<CreateUserDto, User>();
            CreateMap<UpdateUserDto, User>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
                
                  CreateMap<Invoice, InvoiceDto>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
                .ForMember(dest => dest.CreatedByUserName, opt => opt.MapFrom(src => 
                    src.CreatedByUser != null ? $"{src.CreatedByUser.FirstName} {src.CreatedByUser.LastName}".Trim() : ""));

            CreateMap<CreateInvoiceDto, Invoice>();
            CreateMap<UpdateInvoiceDto, Invoice>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
