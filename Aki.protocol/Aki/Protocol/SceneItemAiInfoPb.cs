using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SceneItemAiInfoPb : IMessage<SceneItemAiInfoPb>, IMessage, IEquatable<SceneItemAiInfoPb>, IDeepCloneable<SceneItemAiInfoPb>, IBufferMessage
{
	public enum InfosOneofCase
	{
		None,
		SceneItemPatrolInfoPb
	}

	private UnknownFieldSet _unknownFields;

	public const int SceneItemPatrolInfoPbFieldNumber = 1;

	private object infos_;

	private InfosOneofCase infosCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneItemPatrolInfoPb SceneItemPatrolInfoPb
	{
		get
		{
			if (infosCase_ != InfosOneofCase.SceneItemPatrolInfoPb)
			{
				return null;
			}
			return (SceneItemPatrolInfoPb)infos_;
		}
		set
		{
			infos_ = value;
			infosCase_ = ((value != null) ? InfosOneofCase.SceneItemPatrolInfoPb : InfosOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfosOneofCase InfosCase => infosCase_;

	public static SceneItemAiInfoPb Create()
	{
		return new SceneItemAiInfoPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneItemAiInfoPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneItemAiInfoPb(SceneItemAiInfoPb other)
		: this()
	{
		if (other.InfosCase == InfosOneofCase.SceneItemPatrolInfoPb)
		{
			SceneItemPatrolInfoPb = other.SceneItemPatrolInfoPb.Clone();
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneItemAiInfoPb Clone()
	{
		return new SceneItemAiInfoPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearInfos()
	{
		infosCase_ = InfosOneofCase.None;
		infos_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SceneItemAiInfoPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SceneItemAiInfoPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(SceneItemPatrolInfoPb, other.SceneItemPatrolInfoPb))
		{
			return false;
		}
		if (InfosCase != other.InfosCase)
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
		if (infosCase_ == InfosOneofCase.SceneItemPatrolInfoPb)
		{
			num ^= SceneItemPatrolInfoPb.GetHashCode();
		}
		num ^= (int)infosCase_;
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
		if (infosCase_ == InfosOneofCase.SceneItemPatrolInfoPb)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)SceneItemPatrolInfoPb);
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
		if (infosCase_ == InfosOneofCase.SceneItemPatrolInfoPb)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SceneItemPatrolInfoPb);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SceneItemAiInfoPb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.InfosCase == InfosOneofCase.SceneItemPatrolInfoPb)
		{
			if (SceneItemPatrolInfoPb == null)
			{
				SceneItemPatrolInfoPb = new SceneItemPatrolInfoPb();
			}
			SceneItemPatrolInfoPb.MergeFrom(other.SceneItemPatrolInfoPb);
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			SceneItemPatrolInfoPb sceneItemPatrolInfoPb = new SceneItemPatrolInfoPb();
			if (infosCase_ == InfosOneofCase.SceneItemPatrolInfoPb)
			{
				sceneItemPatrolInfoPb.MergeFrom(SceneItemPatrolInfoPb);
			}
			input.ReadMessage((IMessage)(object)sceneItemPatrolInfoPb);
			SceneItemPatrolInfoPb = sceneItemPatrolInfoPb;
		}
	}
}
