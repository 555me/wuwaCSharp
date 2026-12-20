using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.LowMemoryChangeSceneStartNotify)]
public sealed class LowMemoryChangeSceneStartNotify : IMessage<LowMemoryChangeSceneStartNotify>, IMessage, IEquatable<LowMemoryChangeSceneStartNotify>, IDeepCloneable<LowMemoryChangeSceneStartNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IsSwitchHLODFieldNumber = 3;

	private bool isSwitchHLOD_;

	public const int AssignLoadingBackgroundImagePathFieldNumber = 5;

	private string assignLoadingBackgroundImagePath_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsSwitchHLOD
	{
		get
		{
			return isSwitchHLOD_;
		}
		set
		{
			isSwitchHLOD_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string AssignLoadingBackgroundImagePath
	{
		get
		{
			return assignLoadingBackgroundImagePath_;
		}
		set
		{
			assignLoadingBackgroundImagePath_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	public static LowMemoryChangeSceneStartNotify Create()
	{
		return new LowMemoryChangeSceneStartNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LowMemoryChangeSceneStartNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LowMemoryChangeSceneStartNotify(LowMemoryChangeSceneStartNotify other)
		: this()
	{
		isSwitchHLOD_ = other.isSwitchHLOD_;
		assignLoadingBackgroundImagePath_ = other.assignLoadingBackgroundImagePath_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LowMemoryChangeSceneStartNotify Clone()
	{
		return new LowMemoryChangeSceneStartNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LowMemoryChangeSceneStartNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LowMemoryChangeSceneStartNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IsSwitchHLOD != other.IsSwitchHLOD)
		{
			return false;
		}
		if (AssignLoadingBackgroundImagePath != other.AssignLoadingBackgroundImagePath)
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
		if (IsSwitchHLOD)
		{
			num ^= IsSwitchHLOD.GetHashCode();
		}
		if (AssignLoadingBackgroundImagePath.Length != 0)
		{
			num ^= AssignLoadingBackgroundImagePath.GetHashCode();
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
		if (IsSwitchHLOD)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(IsSwitchHLOD);
		}
		if (AssignLoadingBackgroundImagePath.Length != 0)
		{
			output.WriteRawTag((byte)42);
			output.WriteString(AssignLoadingBackgroundImagePath);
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
		if (IsSwitchHLOD)
		{
			num += 2;
		}
		if (AssignLoadingBackgroundImagePath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AssignLoadingBackgroundImagePath);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LowMemoryChangeSceneStartNotify other)
	{
		if (other != null)
		{
			if (other.IsSwitchHLOD)
			{
				IsSwitchHLOD = other.IsSwitchHLOD;
			}
			if (other.AssignLoadingBackgroundImagePath.Length != 0)
			{
				AssignLoadingBackgroundImagePath = other.AssignLoadingBackgroundImagePath;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 24u:
				IsSwitchHLOD = input.ReadBool();
				break;
			case 42u:
				AssignLoadingBackgroundImagePath = input.ReadString();
				break;
			}
		}
	}
}
