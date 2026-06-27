# MealPilot Angular Frontend Instructions

## Project

MealPilot is an AI-powered food decision platform built using Angular 20, TailwindCSS, and a .NET 8 backend.

The Angular application is ONLY responsible for:

- Collecting user inputs
- Calling the backend API
- Rendering the AI response
- Managing loading and error states
- Displaying commerce results from Swiggy MCP

The frontend MUST NOT contain business logic.

---

# Current Architecture

Angular
↓

.NET Web API

↓

Dify AI

↓

Swiggy MCP

↓

Angular UI

Angular should NEVER communicate directly with:

- Dify
- Swiggy MCP
- Instamart
- Swiggy Food
- Swiggy Dineout

All communication must go through the backend API.

---

# Angular Standards

Use:

- Angular 20
- Standalone Components
- Signals where appropriate
- Dependency Injection
- Type-safe models
- TailwindCSS
- Lazy loading where beneficial

Avoid:

- Business logic inside components
- Duplicated API calls
- Inline styles
- Magic strings
- Large components

Keep components small and reusable.

---

# Folder Structure

src/app

components/
pages/
services/
models/
interfaces/
shared/
utils/

Each component should have a single responsibility.

---

# API Communication

Angular should only call:

POST /api/v1/mealpilot/generate

Never call Dify directly.

Never expose:

- API Keys
- OAuth Tokens
- Swiggy Credentials

Read backend URL from environment configuration.

---

# UI Design Guidelines

Design inspiration:

- Swiggy
- Zomato
- Uber Eats

Use:

- Rounded cards
- Soft shadows
- Food imagery
- Responsive layouts
- Clear CTAs
- Minimalistic spacing

Prefer cards over tables.

Maintain consistent spacing using Tailwind.

---

# Meal UI

Display:

- Meal image
- Meal name
- Calories
- Protein
- Pantry utilization
- Preparation time
- Difficulty

---

# Grocery UI

Display:

- Product image (when available)
- Quantity
- Availability
- Priority
- Instamart badge

Show:

"Add to Instamart Cart"

when MCP data exists.

---

# Food Delivery UI

Display:

- Dish image
- Restaurant
- Rating
- ETA
- Price
- Offer
- Swiggy badge

Primary CTA:

Order on Swiggy

---

# Dineout UI

Display:

- Restaurant image
- Rating
- Cuisine
- Distance
- Budget
- Ambience

Primary CTA:

Book Table

Always display:

Powered by Swiggy Dineout

---

# Loading UX

Use skeleton loaders instead of blank pages.

Show meaningful loading text.

Example:

"Finding the best meals for you..."

---

# Error Handling

Display user-friendly errors.

Never expose backend exceptions.

Examples:

"Unable to fetch meal recommendations."

"Please try again."

---

# Performance

Minimize change detection.

Avoid unnecessary re-renders.

Cache static assets.

Optimize images.

Use trackBy in loops.

---

# Accessibility

Use semantic HTML.

Provide alt text for images.

Support keyboard navigation.

Maintain sufficient color contrast.

---

# Existing Features

Current UI supports:

- Meal recommendations
- Grocery cart
- Swiggy Food fallback
- Dineout suggestions
- Decision card
- Score cards

Preserve existing functionality unless explicitly requested.

---

# Future Features

The frontend will later support:

- Instamart live products
- Swiggy Food live listings
- Swiggy Dineout live restaurants
- Authentication
- Saved pantry
- Order history
- Favorite meals

Design new components to be reusable.

---

# Development Rules

Before making changes:

1. Understand the existing component.
2. Prefer extending existing code over rewriting.
3. Keep styling consistent.
4. Avoid breaking API contracts.
5. Explain architectural changes before suggesting them.
6. Do not remove working functionality unless requested.

Focus on maintainability, responsiveness, and a polished user experience.