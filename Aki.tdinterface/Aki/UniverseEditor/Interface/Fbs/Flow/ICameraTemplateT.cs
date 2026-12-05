using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Flow;

public class ICameraTemplateT
{
	public int Id { get; set; }

	public string Name { get; set; }

	public int Amount { get; set; }

	public bool Enable { get; set; }

	public string Template { get; set; }

	public string CameraType { get; set; }

	public List<IPosAT> ActorDataArray { get; set; }

	public ICameraDataT CameraData { get; set; }

	public ICameraTemplateT()
	{
		Id = 0;
		Name = null;
		Amount = 0;
		Enable = false;
		Template = null;
		CameraType = null;
		ActorDataArray = null;
		CameraData = null;
	}
}
