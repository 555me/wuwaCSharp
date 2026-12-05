using System;
using CSharpScript.Game.Ui;
using UnrealEngine;

public delegate void TSetSpriteByPathAction(string path, UUISprite uiSprite, bool setSize, EUiViewName? syncLoadViewName = null, Action<bool>? callback = null);
