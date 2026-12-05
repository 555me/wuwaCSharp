public interface IPreemptiveFrameTask
{
	int Priority { get; set; }

	TPreemptiveExecuteMethod Execute { get; set; }

	TPreemptiveExecuteMethod? FrameExecute { get; set; }

	TPreemptiveIsCompleteMethod? IsComplete { get; set; }

	TPreemptiveCancelMethod? Cancel { get; set; }

	TGetPreemptiveResultMethod? GetResult { get; set; }
}
