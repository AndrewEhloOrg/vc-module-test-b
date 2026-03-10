using System.Collections.Generic;
using VirtoCommerce.Platform.Core.Settings;

namespace AndrewEhloOrg.TestB.Core;

public static class ModuleConstants
{
    public static class Security
    {
        public static class Permissions
        {
            public const string Access = "test-b:access";
            public const string Create = "test-b:create";
            public const string Read = "test-b:read";
            public const string Update = "test-b:update";
            public const string Delete = "test-b:delete";

            public static string[] AllPermissions { get; } =
            [
                Access,
                Create,
                Read,
                Update,
                Delete,
            ];
        }
    }

    public static class Settings
    {
        public static class General
        {
            public static SettingDescriptor TestBEnabled { get; } = new()
            {
                Name = "TestB.Enabled",
                GroupName = "TestB|General",
                ValueType = SettingValueType.Boolean,
                DefaultValue = false,
            };

            public static IEnumerable<SettingDescriptor> AllGeneralSettings
            {
                get
                {
                    yield return TestBEnabled;
                }
            }
        }

        public static IEnumerable<SettingDescriptor> AllSettings
        {
            get
            {
                return General.AllGeneralSettings;
            }
        }
    }
}
