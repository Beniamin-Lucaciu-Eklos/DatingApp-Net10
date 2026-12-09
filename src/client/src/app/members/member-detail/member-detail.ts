import { Component, inject, OnInit, signal, WritableSignal } from '@angular/core';
import { MembersService } from '../../_services/members.service';
import { Member } from '../../_models/member';
import { ActivatedRoute } from '@angular/router';
import { TabsModule } from 'ngx-bootstrap/tabs';
import { GalleryItem, GalleryModule, ImageItem } from 'ng-gallery'

@Component({
  selector: 'app-member-detail',
  imports: [TabsModule, GalleryModule],
  templateUrl: './member-detail.html',
  styleUrl: './member-detail.css',
})
export class MemberDetail implements OnInit {
  private memberService = inject(MembersService);
  private route = inject(ActivatedRoute);
  member: WritableSignal<Member | null> = signal(null);
  images: WritableSignal<GalleryItem[]> = signal([]);

  ngOnInit(): void {
    this.loadMember();
  }

  loadMember() {
    const username = this.route.snapshot.paramMap.get('username');
    if (!username) return;

    this.memberService.getMember(username).subscribe({
      next: member => {
        this.member?.set(member);
        this.member()?.photos.map(p => {
          this.images().push(new ImageItem({ src: p.url, thumb: p.url }));
        })
      }
    });

  }

}
