namespace Sharphereal.AOTRedirector;

public class NewlyAddedPropertyTest
{
	public int IntProperty { get; set; }

	public int IntProperty_Redirect
	{
		get
		{
			Patch_NewlyAddedPropertyTest fieldRedirectExtensionObject = BackendCache.s_Backend.GetFieldRedirectExtensionObject<Patch_NewlyAddedPropertyTest>(this);
			return fieldRedirectExtensionObject.IntProperty_k_BackingField;
		}
		set
		{
			Patch_NewlyAddedPropertyTest fieldRedirectExtensionObject = BackendCache.s_Backend.GetFieldRedirectExtensionObject<Patch_NewlyAddedPropertyTest>(this);
			fieldRedirectExtensionObject.IntProperty_k_BackingField = value;
		}
	}

	public static int s_IntProperty { get; set; }

	public int s_IntProperty_Redirect
	{
		get
		{
			Backend backend = new Backend("fake");
			Patch_NewlyAddedPropertyTest fieldRedirectExtensionObject = backend.GetFieldRedirectExtensionObject<Patch_NewlyAddedPropertyTest>(Patch_NewlyAddedPropertyTest.s_NewlyAddedPropertyTestKey);
			return fieldRedirectExtensionObject.IntProperty_k_BackingField;
		}
		set
		{
			Backend backend = new Backend("fake");
			Patch_NewlyAddedPropertyTest fieldRedirectExtensionObject = backend.GetFieldRedirectExtensionObject<Patch_NewlyAddedPropertyTest>(Patch_NewlyAddedPropertyTest.s_NewlyAddedPropertyTestKey);
			fieldRedirectExtensionObject.IntProperty_k_BackingField = value;
		}
	}
}
