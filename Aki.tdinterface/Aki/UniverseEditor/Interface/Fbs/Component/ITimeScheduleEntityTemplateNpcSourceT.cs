using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITimeScheduleEntityTemplateNpcSourceT
{
	public ETimeScheduleNpcSourceType Type { get; set; }

	public List<string> TemplateIds { get; set; }

	public ITimeScheduleEntityTemplateNpcSourceT()
	{
		Type = ETimeScheduleNpcSourceType.EntityTemplate;
		TemplateIds = null;
	}
}
