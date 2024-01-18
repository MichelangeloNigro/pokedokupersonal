using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OptionsSingleton : SingletonDDOl<OptionsSingleton>
{

public bool normalized=false;
public bool types=true;
public bool region=true;
public bool evoCon=true;
public bool Chain=true;
public bool Leggendary=true;

 public difficulty diff = difficulty.random;
 public bool kanto=true;
 public bool Jotho=true;
 public bool Hoenn=true;
 public bool Sinnoh=true;
 public bool Unima=true;
 public bool Kalos=true;
 public bool Alola=true;
 public bool Galar=true;
 public bool Paldea=true;


}
public enum difficulty
{
    random,
    easy,
    medium,
    hard
}