using UnrealEngine;

namespace CSharpScript.Launcher.Define;

public class LauncherDownLoadConfig
{
	private const string TableName = "DownLoadTab";

	public string Title { get; }

	public string ContentTitle { get; }

	public string ContentTitleHd { get; }

	public string ContentTitleSd { get; }

	public string Content { get; }

	public string ContentHd { get; }

	public string ContentSd { get; }

	public LauncherDownLoadConfig(string title, string contentTitle, string contentTitleHd, string contentTitleSd, string content, string contentHd, string contentSd)
	{
		Title = title;
		ContentTitle = contentTitle;
		ContentTitleHd = contentTitleHd;
		ContentTitleSd = contentTitleSd;
		Content = content;
		ContentHd = contentHd;
		ContentSd = contentSd;
	}

	public static string GetTableName()
	{
		return "DownLoadTab";
	}

	public static LauncherDownLoadConfig Parse(UKuroSqliteResultSet rs)
	{
		string title = null;
		if (!rs.GetString("Title", ref title))
		{
			return null;
		}
		string contentTitle = null;
		if (!rs.GetString("ContentTitle", ref contentTitle))
		{
			return null;
		}
		string contentTitleHd = null;
		if (!rs.GetString("ContentTitleHD", ref contentTitleHd))
		{
			return null;
		}
		string contentTitleSd = null;
		if (!rs.GetString("ContentTitleSD", ref contentTitleSd))
		{
			return null;
		}
		string content = null;
		if (!rs.GetString("Content", ref content))
		{
			return null;
		}
		string contentHd = null;
		if (!rs.GetString("ContentHD", ref contentHd))
		{
			return null;
		}
		string contentSd = null;
		if (!rs.GetString("ContentSD", ref contentSd))
		{
			return null;
		}
		return new LauncherDownLoadConfig(title, contentTitle, contentTitleHd, contentTitleSd, content, contentHd, contentSd);
	}
}
