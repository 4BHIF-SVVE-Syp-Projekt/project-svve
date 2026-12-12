import { Component } from '@angular/core';

@Component({
  selector: 'app-admin-page',
  template: `
    <section class="admin-picture-section py-5">
      <div class="container text-center">
        <img
          src="images/admin-dog.jpg"
          alt="Admin"
          class="img-fluid rounded shadow"
          style="max-height: 75vh; object-fit: contain;"
        />
      </div>
    </section>
  `,
})
export class AdminPage {}
