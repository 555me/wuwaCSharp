using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace System;

[Serializable]
[TypeForwardedFrom("mscorlib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089")]
public class BadImageFormatException : SystemException
{
	private readonly string _fileName;

	private readonly string _fusionLog;

	public override string Message
	{
		get
		{
			SetMessageField();
			return _message;
		}
	}

	public string? FileName => _fileName;

	public string? FusionLog => _fusionLog;

	public BadImageFormatException()
		: base(SR.Arg_BadImageFormatException)
	{
		HResult = -2147024885;
	}

	public BadImageFormatException(string? message)
		: base(message)
	{
		HResult = -2147024885;
	}

	public BadImageFormatException(string? message, Exception? inner)
		: base(message, inner)
	{
		HResult = -2147024885;
	}

	public BadImageFormatException(string? message, string? fileName)
		: base(message)
	{
		HResult = -2147024885;
		_fileName = fileName;
	}

	public BadImageFormatException(string? message, string? fileName, Exception? inner)
		: base(message, inner)
	{
		HResult = -2147024885;
		_fileName = fileName;
	}

	[Obsolete("This API supports obsolete formatter-based serialization. It should not be called or extended by application code.", DiagnosticId = "SYSLIB0051", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	protected BadImageFormatException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		_fileName = info.GetString("BadImageFormat_FileName");
		_fusionLog = info.GetString("BadImageFormat_FusionLog");
	}

	[Obsolete("This API supports obsolete formatter-based serialization. It should not be called or extended by application code.", DiagnosticId = "SYSLIB0051", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
		info.AddValue("BadImageFormat_FileName", _fileName, typeof(string));
		info.AddValue("BadImageFormat_FusionLog", _fusionLog, typeof(string));
	}

	private void SetMessageField()
	{
		if (_message == null)
		{
			if (_fileName == null && HResult == -2146233088)
			{
				_message = SR.Arg_BadImageFormatException;
			}
			else
			{
				_message = FileLoadException.FormatFileLoadExceptionMessage(_fileName, HResult);
			}
		}
	}

	public override string ToString()
	{
		string text = GetType().ToString() + ": " + Message;
		if (!string.IsNullOrEmpty(_fileName))
		{
			text = text + "\r\n" + SR.Format(SR.IO_FileName_Name, _fileName);
		}
		if (InnerException != null)
		{
			text = text + " ---> " + InnerException.ToString();
		}
		if (StackTrace != null)
		{
			text = text + "\r\n" + StackTrace;
		}
		if (_fusionLog != null)
		{
			if (text == null)
			{
				text = " ";
			}
			text = text + "\r\n\r\n" + _fusionLog;
		}
		return text;
	}
}
