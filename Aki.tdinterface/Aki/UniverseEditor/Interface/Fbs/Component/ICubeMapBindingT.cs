namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICubeMapBindingT
{
	public string CubeMapActorKey { get; set; }

	public string CubeMapPath { get; set; }

	public ICubeMapBindingT()
	{
		CubeMapActorKey = null;
		CubeMapPath = null;
	}
}
