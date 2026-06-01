//*****************************************************************************
//** 2144. Minimum Cost of Buying Candies With Discount             leetcode **
//*****************************************************************************

int compare(const void* a, const void* b)
{
    return (*(int*)b - *(int*)a);
}

int minimumCost(int* cost, int costSize)
{
    qsort(cost, costSize, sizeof(int), compare);

    int retval = 0;

    for (int x = 0; x < costSize; x++)
    {
        if ((x % 3) != 2)
        {
            retval += cost[x];
        }
    }

    return retval;
}