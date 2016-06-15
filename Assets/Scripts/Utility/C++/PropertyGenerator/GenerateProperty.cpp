#include <iostream>
#include <fstream>
#include <cstring>
#include <stdlib.h>
using namespace std;

int main()
{
    char *inputName = "PropertyIn.txt";
    char *outputName = "PropertyOut.txt";
    ifstream IN;
    IN.open(inputName);
    FILE *OUT = fopen(outputName,"w");
    char *line = new char[100];
    while(IN.getline(line,999))
    {
        char *visibility = strtok(line," ");
        char *serialize = strtok(NULL," ");
        char *type = strtok(NULL," ");
        char *name = strtok(NULL," ");
        if(serialize[0]=='s')
		{
			fprintf(OUT,"	[SerializeField()]\n");
		}

        fprintf(OUT,"	%s %s _%s;\n	public %s %s\n	{\n",visibility,type,name,type,name);
        fprintf(OUT,"		get\n		{\n			return _%s;\n		}\n		set\n		{\n			_%s = value;\n		}\n	}\n\n",name,name);
    }
    IN.close();
    cout<<"DONE!"<<endl;
	system("pause");
    return 0;
}
