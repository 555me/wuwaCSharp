using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SceneItemAiComponentPb : IMessage<SceneItemAiComponentPb>, IMessage, IEquatable<SceneItemAiComponentPb>, IDeepCloneable<SceneItemAiComponentPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EnableFieldNumber = 1;

	private bool enable_;

	public const int AiInfoFieldNumber = 2;

	private SceneItemAiInfoPb aiInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Enable
	{
		get
		{
			return enable_;
		}
		set
		{
			enable_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneItemAiInfoPb AiInfo
	{
		get
		{
			return aiInfo_;
		}
		set
		{
			aiInfo_ = value;
		}
	}

	public static SceneItemAiComponentPb Create()
	{
		return new SceneItemAiComponentPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneItemAiComponentPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneItemAiComponentPb(SceneItemAiComponentPb other)
		: this()
	{
		enable_ = other.enable_;
		aiInfo_ = ((other.aiInfo_ != null) ? other.aiInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneItemAiComponentPb Clone()
	{
		return new SceneItemAiComponentPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SceneItemAiComponentPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SceneItemAiComponentPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Enable != other.Enable)
		{
			return false;
		}
		if (!object.Equals(AiInfo, other.AiInfo))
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
		if (Enable)
		{
			num ^= Enable.GetHashCode();
		}
		if (aiInfo_ != null)
		{
			num ^= AiInfo.GetHashCode();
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
		if (Enable)
		{
			output.WriteRawTag((byte)8);
			output.WriteBool(Enable);
		}
		if (aiInfo_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)AiInfo);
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
		if (Enable)
		{
			num += 2;
		}
		if (aiInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AiInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SceneItemAiComponentPb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Enable)
		{
			Enable = other.Enable;
		}
		if (other.aiInfo_ != null)
		{
			if (aiInfo_ == null)
			{
				AiInfo = new SceneItemAiInfoPb();
			}
			AiInfo.MergeFrom(other.AiInfo);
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 8u:
				Enable = input.ReadBool();
				break;
			case 18u:
				if (aiInfo_ == null)
				{
					AiInfo = new SceneItemAiInfoPb();
				}
				input.ReadMessage((IMessage)(object)AiInfo);
				break;
			}
		}
	}
}
