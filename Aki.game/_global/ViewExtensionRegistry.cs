using System;
using System.Collections.Generic;

public class ViewExtensionRegistry
{
	public static List<IViewExtension> AttachAll(List<IViewExtension> all)
	{
		List<IViewExtension> list = new List<IViewExtension>();
		foreach (IViewExtension item3 in all)
		{
			try
			{
				if (item3.ShouldActivate())
				{
					list.Add(item3);
				}
			}
			catch (Exception item)
			{
				Log.Instance.Error((ELogModule)45, (ELogAuthor)108, "[ViewExtensionRegistry] ShouldActivate failed", new ReadOnlySpan<(string, object)>(("err", (object)item)));
			}
		}
		foreach (IViewExtension item4 in list)
		{
			try
			{
				item4.OnViewStart();
			}
			catch (Exception item2)
			{
				Log.Instance.Error((ELogModule)45, (ELogAuthor)108, "[ViewExtensionRegistry] OnViewStart failed", new ReadOnlySpan<(string, object)>(("err", (object)item2)));
			}
		}
		return list;
	}

	public static void DetachAll(List<IViewExtension> extensions)
	{
		foreach (IViewExtension extension in extensions)
		{
			try
			{
				extension.OnDetach();
			}
			catch (Exception item)
			{
				Log.Instance.Error((ELogModule)45, (ELogAuthor)108, "[ViewExtensionRegistry] OnDetach failed", new ReadOnlySpan<(string, object)>(("err", (object)item)));
			}
		}
	}

	public static void InvokeViewRefresh(List<IViewExtension> extensions)
	{
		foreach (IViewExtension extension in extensions)
		{
			try
			{
				extension.OnViewRefresh();
			}
			catch (Exception item)
			{
				Log.Instance.Error((ELogModule)45, (ELogAuthor)108, "[ViewExtensionRegistry] OnViewRefresh failed", new ReadOnlySpan<(string, object)>(("err", (object)item)));
			}
		}
	}

	public static IEnterGateResult CollectEnterGate(List<IViewExtension> extensions)
	{
		foreach (IViewExtension extension in extensions)
		{
			IEnterGateResult enterGateResult = extension.ContributeEnterGate();
			if (enterGateResult != null && !enterGateResult.Ok)
			{
				return enterGateResult;
			}
		}
		return new IEnterGateResult
		{
			Ok = true
		};
	}
}
