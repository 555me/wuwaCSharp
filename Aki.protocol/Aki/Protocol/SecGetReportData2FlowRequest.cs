using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SecGetReportData2FlowRequest)]
public sealed class SecGetReportData2FlowRequest : IMessage<SecGetReportData2FlowRequest>, IMessage, IEquatable<SecGetReportData2FlowRequest>, IDeepCloneable<SecGetReportData2FlowRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ReportDataFieldNumber = 7;

	private ByteString reportData_ = ByteString.Empty;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ByteString ReportData
	{
		get
		{
			return reportData_;
		}
		set
		{
			reportData_ = ProtoPreconditions.CheckNotNull<ByteString>(value, "value");
		}
	}

	public static SecGetReportData2FlowRequest Create()
	{
		return new SecGetReportData2FlowRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SecGetReportData2FlowRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SecGetReportData2FlowRequest(SecGetReportData2FlowRequest other)
		: this()
	{
		reportData_ = other.reportData_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SecGetReportData2FlowRequest Clone()
	{
		return new SecGetReportData2FlowRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SecGetReportData2FlowRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SecGetReportData2FlowRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ReportData != other.ReportData)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (ReportData.Length != 0)
		{
			num ^= ((object)ReportData).GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= ((object)_unknownFields).GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return GetType().Name;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (ReportData.Length != 0)
		{
			output.WriteRawTag((byte)58);
			output.WriteBytes(ReportData);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (ReportData.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(ReportData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SecGetReportData2FlowRequest other)
	{
		if (other != null)
		{
			if (other.ReportData.Length != 0)
			{
				ReportData = other.ReportData;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0 && (num & 7) != 4)
		{
			if (num != 58)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				ReportData = input.ReadBytes();
			}
		}
	}
}
