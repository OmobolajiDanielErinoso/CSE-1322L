using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

class Family {
  List<Person> family = new List<Person>();

  public void addPerson(string name, int parent1, int parent2) {
    //This method adds a person to the tree.
    family.Add(new Person(name,parent1,parent2));
  }

  public int getIDFromName(string name) {
    //This method converts a name to an id
    foreach(Person x in family) {
      if(x.getName()==name) {
        return x.getID();
      }
    }
    return -1;
  }

  public string getNameFromID(int id) {
    //This method converts an id to a name.
    foreach(Person x in family) {
      if(x.getID()==id) {
        return x.getName();
      }
    }
    return "Unknown";
  }

  public string parentRelationship(string current) {
    //This method calculates the word for a parent, grandparent, great grandparent etc. 
    if(current.Equals("Self")) {
      return "Parent";
    }
    else if(current.Equals("Parent")) {
      return "GrandParent"; 
    }
    else {
      return "Great "+current;
    }
  }

  public string childRelationship(string current) {
    //This method calculates the word for a child, grandchild, great grandchild etc. 
    if(current.Equals("Self")) {
      return "Child";
    }
    else if(current.Equals("Child")) {
      return "GrandChild"; 
    }
    else {
      return "Great "+current;
    }
  }

  public string everyone() {
    //This gives you a list of all people in the tree.
    string returnString="";
    foreach(Person x in family) {
      returnString+=x.getID()+") "+x.getName()+"\n";
    }
    return returnString;
  }

  public List<int> getChildrenIDs(int id) {
        List<int> childrenIDs = new List<int>();

        for (int i = 0; i < family.Count; i++)
        {
            if (family[i].getParent1() == id || family[i].getParent2() == id)
            { childrenIDs.Add(family[i].getID()); }
        }
        return childrenIDs;
    }

  public int[] getParents(int ID) {
        int[] Parents = new int[2];
        Parents[0] = -1;
        Parents[1] = -1;

        for (int i = 0; i < family.Count; i++)
        {
            if (family[i].getID() == ID)
            {
                Parents[0] = family[i].getParent1();
                Parents[1] = family[i].getParent2();

                return Parents;
            }
        }
        return Parents;
  }

  public void printParents(int childID,string relationship) {
        int[] parents = new int[2];
        
        if (childID == -1)
        { return; }

        for (int i = 0; i < family.Count; i++)
        {
            if (family[i].getID() == childID)
            {
                Console.WriteLine(relationship + " " + family[i]);

                parents = getParents(childID);

                for(int k = 0; k < parents.Length; k++)
                {
                    if (relationship.Equals("Great GrandParent"))
                    { printParents(parents[k], "Great Great GrandParent"); }

                    else if (relationship.Equals("GrandParent"))
                    { printParents(parents[k], "Great GrandParent"); }

                    else if (relationship.Equals("Parent"))
                    { printParents(parents[k], "GrandParent"); }

                    else if (relationship.Equals("Self"))
                    { printParents(parents[k], "Parent"); }
                }
            }
        }
  } 

  public void printChildren(int parentID,string relationship) {

        if(parentID == -1)
        { return; }

        for (int i = 0; i < family.Count; i++)
        {
            if (family[i].getID() == parentID)
            {
                Console.WriteLine(relationship + " " + family[i]);

                for (int k = 0; k < family.Count; k++)
                {
                    if (family[k].getParent1() == parentID || family[k].getParent2() == parentID)
                    {
                        if (relationship.Equals("Great GrandChild"))
                        { printChildren(family[k].getID(), "Great Great GrandChild"); }

                        else if (relationship.Equals("GrandChild"))
                        { printChildren(family[k].getID(), "Great GrandChild"); }

                        else if (relationship.Equals("Child"))
                        { printChildren(family[k].getID(), "GrandChild"); }

                        else if (relationship.Equals("Self"))
                        { printChildren(family[k].getID(), "Child"); }
                    }
                }
            }
        }
  }
}
