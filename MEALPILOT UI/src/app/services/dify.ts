import { Injectable } from '@angular/core';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class Dify {

  private apiUrl = `${environment.apiBaseUrl}/api/mealpilot/generate`;

  async generateMealPlan(payload: any): Promise<string> {

    const response = await fetch(this.apiUrl, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json'
      },
      body: JSON.stringify({
        pantry: payload.pantry,
        nutritionGoal: payload.nutritionGoal,
        cuisine: payload.cuisine,
        budget: payload.budget,
        cookingTime: payload.cookingTime,
        familySize: payload.familySize,
        userMessage: payload.userMessage
      })
    });

    if (!response.ok) {
      throw new Error(`MealPilot API failed: ${response.status}`);
    }

    const result = await response.json();

    return result.answer;
  }
}