using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.CameraSettingModifyRequest)]
public sealed class CameraSettingModifyRequest : IMessage<CameraSettingModifyRequest>, IMessage, IEquatable<CameraSettingModifyRequest>, IDeepCloneable<CameraSettingModifyRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CameraSettingFieldNumber = 13;

	private CameraSettingInfo cameraSetting_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CameraSettingInfo CameraSetting
	{
		get
		{
			return cameraSetting_;
		}
		set
		{
			cameraSetting_ = value;
		}
	}

	public static CameraSettingModifyRequest Create()
	{
		return new CameraSettingModifyRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CameraSettingModifyRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CameraSettingModifyRequest(CameraSettingModifyRequest other)
		: this()
	{
		cameraSetting_ = ((other.cameraSetting_ != null) ? other.cameraSetting_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CameraSettingModifyRequest Clone()
	{
		return new CameraSettingModifyRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CameraSettingModifyRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CameraSettingModifyRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(CameraSetting, other.CameraSetting))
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
		if (cameraSetting_ != null)
		{
			num ^= CameraSetting.GetHashCode();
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
		if (cameraSetting_ != null)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)CameraSetting);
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
		if (cameraSetting_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CameraSetting);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CameraSettingModifyRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.cameraSetting_ != null)
		{
			if (cameraSetting_ == null)
			{
				CameraSetting = new CameraSettingInfo();
			}
			CameraSetting.MergeFrom(other.CameraSetting);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
			if (num != 106)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (cameraSetting_ == null)
			{
				CameraSetting = new CameraSettingInfo();
			}
			input.ReadMessage((IMessage)(object)CameraSetting);
		}
	}
}
